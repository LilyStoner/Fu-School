import 'package:flutter/material.dart';
import '../models/exam_schedule_model.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class ExamScheduleScreen extends StatefulWidget {
  final UserModel user;
  const ExamScheduleScreen({super.key, required this.user});

  @override
  State<ExamScheduleScreen> createState() => _ExamScheduleScreenState();
}

class _ExamScheduleScreenState extends State<ExamScheduleScreen> {
  final ApiService _api = ApiService();
  List<ExamScheduleModel> _exams = [];
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final list = await _api.getExamSchedulesForStudent(widget.user.userId);
    setState(() {
      _exams = list;
      _loading = false;
    });
  }

  Color _examTypeColor(String? type) {
    switch (type) {
      case '15-minute': return Colors.green;
      case '45-minute': return Colors.orange;
      case 'Semester': return Colors.red;
      default: return Colors.blue;
    }
  }

  Color _subjectColor(String? code) {
    switch (code) {
      case 'TOAN': return Colors.blue;
      case 'VAN': return Colors.purple;
      case 'ANH': return Colors.teal;
      case 'VAT': return Colors.orange;
      case 'HOA': return Colors.green;
      default: return Colors.indigo;
    }
  }

  @override
  Widget build(BuildContext context) {
    final upcoming = _exams.where((e) => e.isUpcoming).toList();
    final past = _exams.where((e) => !e.isUpcoming).toList();

    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Lịch kiểm tra & Thi', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFFC62828),
        foregroundColor: Colors.white,
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _load,
              child: _exams.isEmpty
                  ? const Center(
                      child: Column(
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          Icon(Icons.quiz, size: 64, color: Colors.grey),
                          SizedBox(height: 12),
                          Text('Không có lịch kiểm tra', style: TextStyle(color: Colors.grey, fontSize: 16)),
                        ],
                      ),
                    )
                  : ListView(
                      padding: const EdgeInsets.all(12),
                      children: [
                        if (upcoming.isNotEmpty) ...[
                          _sectionHeader('Sắp tới (${upcoming.length})', Colors.red),
                          ...upcoming.map((e) => _buildCard(e)),
                        ],
                        if (past.isNotEmpty) ...[
                          const SizedBox(height: 8),
                          _sectionHeader('Đã qua (${past.length})', Colors.grey),
                          ...past.map((e) => _buildCard(e, isPast: true)),
                        ],
                      ],
                    ),
            ),
    );
  }

  Widget _sectionHeader(String text, Color color) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 8),
      child: Row(
        children: [
          Container(width: 4, height: 18, color: color, margin: const EdgeInsets.only(right: 8)),
          Text(text, style: TextStyle(fontWeight: FontWeight.bold, color: color, fontSize: 15)),
        ],
      ),
    );
  }

  Widget _buildCard(ExamScheduleModel e, {bool isPast = false}) {
    final examDate = e.parsedDate;
    final daysLeft = examDate.difference(DateTime.now()).inDays;
    final subColor = _subjectColor(e.subjectCode);
    final typeColor = _examTypeColor(e.examType);

    return Container(
      margin: const EdgeInsets.only(bottom: 10),
      decoration: BoxDecoration(
        color: isPast ? Colors.grey.shade100 : Colors.white,
        borderRadius: BorderRadius.circular(12),
        boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.05), blurRadius: 4, offset: const Offset(0, 2))],
      ),
      child: Padding(
        padding: const EdgeInsets.all(14),
        child: Row(
          children: [
            // Date block
            Container(
              width: 50,
              height: 60,
              decoration: BoxDecoration(
                color: isPast ? Colors.grey.shade200 : typeColor.withOpacity(0.15),
                borderRadius: BorderRadius.circular(10),
              ),
              child: Column(
                mainAxisAlignment: MainAxisAlignment.center,
                children: [
                  Text(
                    '${examDate.day}',
                    style: TextStyle(fontSize: 20, fontWeight: FontWeight.bold, color: isPast ? Colors.grey : typeColor),
                  ),
                  Text(
                    'Tháng ${examDate.month}',
                    style: TextStyle(fontSize: 10, color: isPast ? Colors.grey : typeColor),
                  ),
                ],
              ),
            ),
            const SizedBox(width: 14),
            // Info
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    e.subjectName ?? 'Môn học',
                    style: TextStyle(fontWeight: FontWeight.bold, color: isPast ? Colors.grey : subColor, fontSize: 15),
                  ),
                  const SizedBox(height: 4),
                  Row(
                    children: [
                      _infoChip(Icons.quiz, e.examTypeLabel, typeColor),
                      const SizedBox(width: 6),
                      if (e.room != null) _infoChip(Icons.room, e.room!, Colors.grey),
                    ],
                  ),
                  if (e.startTime != null)
                    Padding(
                      padding: const EdgeInsets.only(top: 4),
                      child: _infoChip(Icons.access_time, '${e.startTime} - ${e.endTime}', Colors.grey),
                    ),
                ],
              ),
            ),
            // Days left badge
            if (!isPast)
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                decoration: BoxDecoration(
                  color: daysLeft <= 3 ? Colors.red.shade50 : Colors.orange.shade50,
                  borderRadius: BorderRadius.circular(8),
                ),
                child: Text(
                  daysLeft <= 0 ? 'Hôm nay' : '${daysLeft}d',
                  style: TextStyle(
                    fontSize: 12,
                    fontWeight: FontWeight.bold,
                    color: daysLeft <= 3 ? Colors.red : Colors.orange,
                  ),
                ),
              ),
          ],
        ),
      ),
    );
  }

  Widget _infoChip(IconData icon, String label, Color color) {
    return Row(
      mainAxisSize: MainAxisSize.min,
      children: [
        Icon(icon, size: 12, color: color),
        const SizedBox(width: 2),
        Text(label, style: TextStyle(fontSize: 11, color: color)),
      ],
    );
  }
}
