import 'package:flutter/material.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class TeacherAttendanceScreen extends StatefulWidget {
  final UserModel user;
  const TeacherAttendanceScreen({super.key, required this.user});

  @override
  State<TeacherAttendanceScreen> createState() => _TeacherAttendanceScreenState();
}

class _TeacherAttendanceScreenState extends State<TeacherAttendanceScreen> {
  final ApiService _api = ApiService();
  List<dynamic> _schedules = [];
  List<dynamic> _filteredSchedules = [];
  bool _loading = true;
  DateTime _selectedDate = DateTime.now();

  @override
  void initState() {
    super.initState();
    _loadSchedules();
  }

  Future<void> _loadSchedules() async {
    setState(() => _loading = true);
    final data = await _api.getTeacherSchedules(widget.user.userId);
    setState(() { 
      _schedules = data; 
      _filterSchedules();
      _loading = false; 
    });
  }

  void _filterSchedules() {
    setState(() {
      _filteredSchedules = _schedules.where((sc) {
        try {
          final scDate = DateTime.parse(sc['date']?.toString() ?? '');
          return scDate.year == _selectedDate.year &&
              scDate.month == _selectedDate.month &&
              scDate.day == _selectedDate.day;
        } catch (_) { return false; }
      }).toList();
    });
  }

  Set<DateTime> _getDaysWithSchedules() {
    final daysSet = <DateTime>{};
    for (var sc in _schedules) {
      try {
        final scDate = DateTime.parse(sc['date']?.toString() ?? '');
        daysSet.add(DateTime(scDate.year, scDate.month, scDate.day));
      } catch (_) {}
    }
    return daysSet;
  }

  Future<void> _selectDate() async {
    final daysWithSchedules = _getDaysWithSchedules();
    final pickedDate = await showDatePicker(
      context: context,
      initialDate: _selectedDate,
      firstDate: DateTime(2020),
      lastDate: DateTime(2030),
      selectableDayPredicate: (DateTime date) {
        final dateOnly = DateTime(date.year, date.month, date.day);
        return daysWithSchedules.contains(dateOnly);
      },
    );
    if (pickedDate != null && pickedDate != _selectedDate) {
      setState(() => _selectedDate = pickedDate);
      _filterSchedules();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Điểm danh', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF00695C),
        foregroundColor: Colors.white,
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _loadSchedules,
              child: Column(
                children: [
                  // Date Picker
                  Container(
                    padding: const EdgeInsets.all(12),
                    color: Colors.white,
                    child: Row(
                      children: [
                        const Icon(Icons.calendar_today, color: Color(0xFF00695C), size: 20),
                        const SizedBox(width: 8),
                        Expanded(
                          child: GestureDetector(
                            onTap: _selectDate,
                            child: Container(
                              padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
                              decoration: BoxDecoration(
                                border: Border.all(color: const Color(0xFF00695C), width: 1),
                                borderRadius: BorderRadius.circular(8),
                              ),
                              child: Text(
                                _formatFullDate(_selectedDate),
                                style: const TextStyle(
                                  fontWeight: FontWeight.w500,
                                  fontSize: 16,
                                  color: Color(0xFF00695C),
                                ),
                              ),
                            ),
                          ),
                        ),
                      ],
                    ),
                  ),
                  // Schedules List
                  Expanded(
                    child: _filteredSchedules.isEmpty
                        ? const Center(child: Text('Không có buổi dạy nào ngày này'))
                        : ListView.builder(
                            padding: const EdgeInsets.all(12),
                            itemCount: _filteredSchedules.length,
                            itemBuilder: (_, i) => _buildScheduleCard(_filteredSchedules[i]),
                          ),
                  ),
                ],
              ),
            ),
    );
  }

  Widget _buildScheduleCard(Map<String, dynamic> sc) {
    final isMarked = sc['isMarked'] == true;
    final date = _formatDate(sc['date']?.toString() ?? '');
    final subject = sc['subject']?['subjectName'] ?? 'Môn học';
    final slot = sc['slot'];
    final slotStr = slot != null ? '${_formatTime(slot['startTime'])} - ${_formatTime(slot['endTime'])}' : '';

    return Container(
      margin: const EdgeInsets.only(bottom: 10),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(12),
        border: Border(left: BorderSide(color: isMarked ? Colors.green : Colors.orange, width: 4)),
        boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.04), blurRadius: 4)],
      ),
      child: ListTile(
        leading: Icon(isMarked ? Icons.check_circle : Icons.pending_actions,
            color: isMarked ? Colors.green : Colors.orange),
        title: Text(subject, style: const TextStyle(fontWeight: FontWeight.bold)),
        subtitle: Text('$date  $slotStr\nPhòng: ${sc['room'] ?? '---'}'),
        isThreeLine: true,
        trailing: isMarked
            ? const Chip(label: Text('Đã điểm danh', style: TextStyle(fontSize: 11, color: Colors.green)))
            : ElevatedButton(
                style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF00695C), foregroundColor: Colors.white, padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 6), textStyle: const TextStyle(fontSize: 12)),
                onPressed: () => _openMarkScreen(sc),
                child: const Text('Điểm danh'),
              ),
      ),
    );
  }

  void _openMarkScreen(Map<String, dynamic> sc) async {
    await Navigator.push(context, MaterialPageRoute(
      builder: (_) => MarkAttendanceScreen(user: widget.user, schedule: sc),
    ));
    _loadSchedules(); // refresh after marking
  }

  String _formatDate(String d) {
    try {
      final dt = DateTime.parse(d);
      const days = ['T2','T3','T4','T5','T6','T7','CN'];
      return '${days[dt.weekday-1]} ${dt.day}/${dt.month}/${dt.year}';
    } catch (_) { return d; }
  }

  String _formatFullDate(DateTime dt) {
    const days = ['T2','T3','T4','T5','T6','T7','CN'];
    return '${days[dt.weekday-1]} ${dt.day}/${dt.month}/${dt.year}';
  }

  String _formatTime(String? t) {
    if (t == null) return '';
    return t.substring(0, 5);
  }
}

class MarkAttendanceScreen extends StatefulWidget {
  final UserModel user;
  final Map<String, dynamic> schedule;
  const MarkAttendanceScreen({super.key, required this.user, required this.schedule});

  @override
  State<MarkAttendanceScreen> createState() => _MarkAttendanceScreenState();
}

class _MarkAttendanceScreenState extends State<MarkAttendanceScreen> {
  final ApiService _api = ApiService();
  List<Map<String, dynamic>> _students = [];
  bool _loading = true;
  bool _saving = false;

  @override
  void initState() { super.initState(); _loadStudents(); }

  Future<void> _loadStudents() async {
    setState(() => _loading = true);
    final scheduleId = widget.schedule['scheduleId'];
    final data = await _api.getStudentsForSchedule(scheduleId);
    setState(() {
      _students = List<Map<String, dynamic>>.from(data);
      _loading = false;
    });
  }

  Future<void> _save() async {
    setState(() => _saving = true);
    final scheduleId = widget.schedule['scheduleId'];
    final items = _students.map((s) => {'userId': s['userId'], 'status': s['status'], 'note': s['note']}).toList();
    final ok = await _api.bulkMarkAttendance(scheduleId, items);
    setState(() => _saving = false);
    if (ok && mounted) {
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Điểm danh thành công!'), backgroundColor: Colors.green));
      Navigator.pop(context);
    }
  }

  void _setAll(String status) {
    setState(() { for (var s in _students) { s['status'] = status; } });
  }

  @override
  Widget build(BuildContext context) {
    final subject = widget.schedule['subject']?['subjectName'] ?? '';
    final date = widget.schedule['date']?.toString().split('T')[0] ?? '';
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: Text('Điểm danh - $subject', style: const TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF00695C),
        foregroundColor: Colors.white,
        actions: [
          if (!_loading) PopupMenuButton<String>(
            icon: const Icon(Icons.more_vert),
            onSelected: _setAll,
            itemBuilder: (_) => [
              const PopupMenuItem(value: 'Present', child: Text('Tất cả có mặt')),
              const PopupMenuItem(value: 'Absent', child: Text('Tất cả vắng')),
            ],
          ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : Column(
              children: [
                Container(
                  padding: const EdgeInsets.all(12),
                  color: const Color(0xFF00695C).withOpacity(0.1),
                  child: Row(children: [
                    const Icon(Icons.calendar_today, size: 16, color: Color(0xFF00695C)),
                    const SizedBox(width: 8),
                    Text(date, style: const TextStyle(fontWeight: FontWeight.bold, color: Color(0xFF00695C))),
                    const SizedBox(width: 16),
                    Text('${_students.length} học sinh', style: const TextStyle(color: Colors.grey)),
                  ]),
                ),
                Expanded(
                  child: ListView.builder(
                    padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
                    itemCount: _students.length,
                    itemBuilder: (_, i) => _buildStudentRow(_students[i]),
                  ),
                ),
                Padding(
                  padding: const EdgeInsets.all(16),
                  child: SizedBox(
                    width: double.infinity,
                    height: 48,
                    child: ElevatedButton.icon(
                      onPressed: _saving ? null : _save,
                      icon: _saving ? const SizedBox(width: 20, height: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white)) : const Icon(Icons.save),
                      label: Text(_saving ? 'Đang lưu...' : 'Lưu điểm danh'),
                      style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF00695C), foregroundColor: Colors.white),
                    ),
                  ),
                ),
              ],
            ),
    );
  }

  Widget _buildStudentRow(Map<String, dynamic> student) {
    final status = student['status'] ?? 'Present';
    final Color statusColor;
    switch (status) {
      case 'Present': statusColor = Colors.green; break;
      case 'Absent':  statusColor = Colors.red; break;
      case 'Late':    statusColor = Colors.orange; break;
      case 'Excused': statusColor = Colors.blue; break;
      default:        statusColor = Colors.grey;
    }

    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 8),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(10),
        border: Border(left: BorderSide(color: statusColor, width: 3)),
      ),
      child: Row(
        children: [
          Expanded(child: Text(student['fullName'] ?? '?', style: const TextStyle(fontWeight: FontWeight.bold))),
          const SizedBox(width: 8),
          DropdownButton<String>(
            value: status,
            isDense: true,
            underline: const SizedBox(),
            items: [
              DropdownMenuItem(value: 'Present', child: Text('Có mặt', style: TextStyle(color: Colors.green, fontSize: 12))),
              DropdownMenuItem(value: 'Late',    child: Text('Đi trễ',  style: TextStyle(color: Colors.orange, fontSize: 12))),
              DropdownMenuItem(value: 'Excused', child: Text('Có phép', style: TextStyle(color: Colors.blue, fontSize: 12))),
              DropdownMenuItem(value: 'Absent',  child: Text('Vắng',    style: TextStyle(color: Colors.red, fontSize: 12))),
            ],
            onChanged: (v) => setState(() => student['status'] = v),
          ),
        ],
      ),
    );
  }
}
