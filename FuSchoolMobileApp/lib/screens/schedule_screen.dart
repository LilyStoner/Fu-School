import 'package:flutter/material.dart';
import '../models/schedule_model.dart';
import '../services/api_service.dart';
import 'package:intl/intl.dart';

class ScheduleScreen extends StatefulWidget {
  final int userId;
  final bool isTeacher;
  const ScheduleScreen({super.key, required this.userId, this.isTeacher = false});

  @override
  State<ScheduleScreen> createState() => _ScheduleScreenState();
}

class _ScheduleScreenState extends State<ScheduleScreen> {
  final ApiService _apiService = ApiService();
  DateTime _selectedDate = DateTime.now();
  late List<DateTime> _weekDays;
  late Future<List<ScheduleModel>> _scheduleFuture;

  @override
  void initState() {
    super.initState();
    _calculateWeek();
    _loadSchedule();
  }

  void _calculateWeek() {
    int currentWeekday = _selectedDate.weekday; 
    DateTime monday = _selectedDate.subtract(Duration(days: currentWeekday - 1));
    _weekDays = List.generate(7, (index) => monday.add(Duration(days: index)));
  }

  void _loadSchedule() {
    String formattedDate = DateFormat('yyyy-MM-dd').format(_selectedDate);
    if (widget.isTeacher) {
      // For teachers, currently we only have week schedule in the new endpoint
      // I'll add getTeacherScheduleByDate to ApiService
      _scheduleFuture = _apiService.getTeacherScheduleByDate(widget.userId, formattedDate);
    } else {
      _scheduleFuture = _apiService.getScheduleByDate(widget.userId, formattedDate);
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: Text(widget.isTeacher ? 'Lịch giảng dạy' : 'Lịch học', style: const TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: Colors.blue[800],
        foregroundColor: Colors.white,
        elevation: 0,
        actions: [
          IconButton(
            icon: const Icon(Icons.calendar_month),
            onPressed: () async {
              final picked = await showDatePicker(
                context: context,
                initialDate: _selectedDate,
                firstDate: DateTime(2020),
                lastDate: DateTime(2030),
              );
              if (picked != null) {
                setState(() {
                  _selectedDate = picked;
                  _calculateWeek();
                  _loadSchedule();
                });
              }
            },
          )
        ],
      ),
      body: Column(
        children: [
          // Week Day Selector
          Container(
            padding: const EdgeInsets.symmetric(vertical: 16),
            decoration: BoxDecoration(
              color: Colors.blue[800],
              borderRadius: const BorderRadius.only(bottomLeft: Radius.circular(30), bottomRight: Radius.circular(30)),
            ),
            child: Row(
              mainAxisAlignment: MainAxisAlignment.spaceEvenly,
              children: _weekDays.map((day) => _buildDayItem(day)).toList(),
            ),
          ),
          
          const SizedBox(height: 10),
          
          // Schedule List
          Expanded(
            child: FutureBuilder<List<ScheduleModel>>(
              future: _scheduleFuture,
              builder: (context, snapshot) {
                if (snapshot.connectionState == ConnectionState.waiting) {
                  return const Center(child: CircularProgressIndicator());
                }
                
                final schedules = snapshot.data ?? [];
                if (schedules.isEmpty) {
                  return _buildEmptyState();
                }

                return ListView.builder(
                  padding: const EdgeInsets.all(16),
                  itemCount: schedules.length,
                  itemBuilder: (context, index) => _buildScheduleCard(schedules[index]),
                );
              },
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildDayItem(DateTime day) {
    bool isSelected = day.day == _selectedDate.day && day.month == _selectedDate.month;
    return GestureDetector(
      onTap: () {
        setState(() {
          _selectedDate = day;
          _loadSchedule();
        });
      },
      child: Column(
        children: [
          Text(
            DateFormat('E').format(day).substring(0, 1),
            style: TextStyle(color: isSelected ? Colors.white : Colors.white70, fontSize: 12),
          ),
          const SizedBox(height: 8),
          Container(
            padding: const EdgeInsets.all(10),
            decoration: BoxDecoration(
              color: isSelected ? Colors.white : Colors.transparent,
              shape: BoxShape.circle,
            ),
            child: Text(
              day.day.toString(),
              style: TextStyle(
                color: isSelected ? Colors.blue[800] : Colors.white,
                fontWeight: FontWeight.bold,
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildScheduleCard(ScheduleModel schedule) {
    return Container(
      margin: const EdgeInsets.only(bottom: 16),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          // Time column
          Column(
            children: [
              Text(schedule.slot.startTime.substring(0, 5), style: const TextStyle(fontWeight: FontWeight.bold)),
              Container(width: 2, height: 40, color: Colors.blue[100]),
              Text(schedule.slot.endTime.substring(0, 5), style: const TextStyle(color: Colors.grey, fontSize: 12)),
            ],
          ),
          const SizedBox(width: 16),
          // Info card
          Expanded(
            child: Container(
              padding: const EdgeInsets.all(16),
              decoration: BoxDecoration(
                color: Colors.white,
                borderRadius: BorderRadius.circular(16),
                boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.05), blurRadius: 10)],
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text(schedule.subject.subjectCode, 
                        style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16, color: Colors.blue)),
                      Container(
                        padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                        decoration: BoxDecoration(
                          color: schedule.isOnline ? Colors.green[50] : Colors.orange[50],
                          borderRadius: BorderRadius.circular(8),
                        ),
                        child: Text(
                          schedule.isOnline ? "Online" : "Offline",
                          style: TextStyle(color: schedule.isOnline ? Colors.green[700] : Colors.orange[700], fontSize: 10, fontWeight: FontWeight.bold),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 4),
                  Text(schedule.subject.subjectName, style: const TextStyle(fontSize: 13, color: Colors.black87)),
                  const Divider(height: 20),
                  Row(
                    children: [
                      const Icon(Icons.class_, size: 14, color: Colors.blue),
                      const SizedBox(width: 4),
                      Text("Lớp: ${schedule.className ?? '---'}", style: const TextStyle(fontSize: 12, color: Colors.blue, fontWeight: FontWeight.bold)),
                      const SizedBox(width: 16),
                      const Icon(Icons.room, size: 14, color: Colors.grey),
                      const SizedBox(width: 4),
                      Text("Phòng: ${schedule.room ?? '---'}", style: const TextStyle(fontSize: 12, color: Colors.grey)),
                    ],
                  ),
                  const SizedBox(height: 8),
                  Row(
                    children: [
                      const Icon(Icons.access_time, size: 14, color: Colors.grey),
                      const SizedBox(width: 4),
                      Text("Tiết: ${schedule.slot.slotId}", style: const TextStyle(fontSize: 12, color: Colors.grey)),
                      if (widget.isTeacher && schedule.studentName != null) ...[
                        const SizedBox(width: 16),
                        const Icon(Icons.person, size: 14, color: Colors.orange),
                        const SizedBox(width: 4),
                        Expanded(child: Text("HS: ${schedule.studentName}", style: const TextStyle(fontSize: 12, color: Colors.orange, overflow: TextOverflow.ellipsis))),
                      ],
                    ],
                  ),
                ],
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildEmptyState() {
    return Center(
      child: Column(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          Icon(Icons.event_available, size: 80, color: Colors.grey[300]),
          const SizedBox(height: 16),
          const Text("Hôm nay bạn không có lịch học", style: TextStyle(color: Colors.grey, fontSize: 16)),
          const SizedBox(height: 8),
          const Text("Hãy tận hưởng thời gian nghỉ ngơi nhé!", style: TextStyle(color: Colors.grey, fontSize: 12)),
        ],
      ),
    );
  }
}
