import 'package:flutter/material.dart';
import '../models/assignment_model.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class AssignmentScreen extends StatefulWidget {
  final UserModel user;
  const AssignmentScreen({super.key, required this.user});

  @override
  State<AssignmentScreen> createState() => _AssignmentScreenState();
}

class _AssignmentScreenState extends State<AssignmentScreen> {
  final ApiService _api = ApiService();
  List<AssignmentModel> _all = [];
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    List<AssignmentModel> list;
    if (widget.user.isTeacher) {
      list = await _api.getAssignmentsByTeacher(widget.user.userId);
    } else {
      list = await _api.getAssignmentsForStudent(widget.user.userId);
    }
    setState(() {
      _all = list;
      _loading = false;
    });
  }

  Color _subjectColor(String? code) {
    switch (code) {
      case 'TOAN': return Colors.blue;
      case 'VAN': return Colors.purple;
      case 'ANH': return Colors.teal;
      case 'VAT': return Colors.orange;
      case 'HOA': return Colors.green;
      case 'SINH': return Colors.lightGreen;
      case 'SU': return Colors.brown;
      case 'DIA': return Colors.cyan;
      case 'TIN': return Colors.indigo;
      case 'GDCD': return Colors.pink;
      default: return Colors.grey;
    }
  }

  @override
  Widget build(BuildContext context) {
    final upcoming = _all.where((a) => !a.isOverdue).toList();
    final overdue = _all.where((a) => a.isOverdue).toList();

    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Bài tập', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF6A1B9A),
        foregroundColor: Colors.white,
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : RefreshIndicator(
              onRefresh: _load,
              child: _all.isEmpty
                  ? const Center(
                      child: Column(
                        mainAxisAlignment: MainAxisAlignment.center,
                        children: [
                          Icon(Icons.assignment_turned_in, size: 64, color: Colors.grey),
                          SizedBox(height: 12),
                          Text('Không có bài tập', style: TextStyle(color: Colors.grey, fontSize: 16)),
                        ],
                      ),
                    )
                  : ListView(
                      padding: const EdgeInsets.all(12),
                      children: [
                        if (upcoming.isNotEmpty) ...[
                          _sectionHeader('Sắp đến hạn (${upcoming.length})', Colors.green),
                          ...upcoming.map((a) => _buildCard(a)),
                        ],
                        if (overdue.isNotEmpty) ...[
                          const SizedBox(height: 8),
                          _sectionHeader('Đã quá hạn (${overdue.length})', Colors.red),
                          ...overdue.map((a) => _buildCard(a, isOverdue: true)),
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

  Widget _buildCard(AssignmentModel a, {bool isOverdue = false}) {
    final subColor = _subjectColor(a.subjectCode);
    return GestureDetector(
      onTap: () => _showDetail(a),
      child: Container(
        margin: const EdgeInsets.only(bottom: 10),
        decoration: BoxDecoration(
          color: Colors.white,
          borderRadius: BorderRadius.circular(12),
          border: isOverdue ? Border.all(color: Colors.red.shade200) : null,
          boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.05), blurRadius: 4, offset: const Offset(0, 2))],
        ),
        child: ListTile(
          leading: CircleAvatar(
            backgroundColor: subColor.withOpacity(0.15),
            child: Text(a.subjectCode?.substring(0, 1) ?? '?', style: TextStyle(color: subColor, fontWeight: FontWeight.bold)),
          ),
          title: Text(a.title, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14)),
          subtitle: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              if (a.subjectName != null)
                Text(a.subjectName!, style: TextStyle(color: subColor, fontSize: 12)),
              if (a.teacherName != null)
                Text('GV: ${a.teacherName}', style: const TextStyle(fontSize: 12, color: Colors.grey)),
            ],
          ),
          trailing: a.dueDate != null
              ? Container(
                  padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
                  decoration: BoxDecoration(
                    color: isOverdue ? Colors.red.shade50 : Colors.green.shade50,
                    borderRadius: BorderRadius.circular(8),
                  ),
                  child: Column(
                    mainAxisSize: MainAxisSize.min,
                    children: [
                      Text(
                        _formatDueDate(a.dueDate!),
                        style: TextStyle(fontSize: 11, fontWeight: FontWeight.bold, color: isOverdue ? Colors.red : Colors.green),
                      ),
                      Text(isOverdue ? 'Quá hạn' : 'Hạn nộp', style: TextStyle(fontSize: 10, color: isOverdue ? Colors.red : Colors.green)),
                    ],
                  ),
                )
              : null,
        ),
      ),
    );
  }

  void _showDetail(AssignmentModel a) {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (_) => DraggableScrollableSheet(
        initialChildSize: 0.5,
        maxChildSize: 0.9,
        minChildSize: 0.3,
        expand: false,
        builder: (_, ctrl) => Padding(
          padding: const EdgeInsets.all(20),
          child: ListView(controller: ctrl, children: [
            const Center(child: SizedBox(width: 40, height: 4, child: DecoratedBox(decoration: BoxDecoration(color: Colors.grey, borderRadius: BorderRadius.all(Radius.circular(2)))))),
            const SizedBox(height: 16),
            Text(a.title, style: const TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
            const SizedBox(height: 8),
            if (a.subjectName != null) _detailRow(Icons.book, a.subjectName!),
            if (a.teacherName != null) _detailRow(Icons.person, 'GV: ${a.teacherName}'),
            if (a.dueDate != null) _detailRow(Icons.calendar_today, 'Hạn nộp: ${a.dueDate}'),
            const Divider(height: 24),
            const Text('Mô tả:', style: TextStyle(fontWeight: FontWeight.bold)),
            const SizedBox(height: 8),
            Text(a.description ?? 'Không có mô tả', style: const TextStyle(color: Colors.black87)),
          ]),
        ),
      ),
    );
  }

  Widget _detailRow(IconData icon, String text) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 4),
      child: Row(
        children: [
          Icon(icon, size: 16, color: Colors.grey),
          const SizedBox(width: 8),
          Expanded(child: Text(text, style: const TextStyle(color: Colors.black87))),
        ],
      ),
    );
  }

  String _formatDueDate(String dateStr) {
    try {
      final d = DateTime.parse(dateStr);
      return '${d.day}/${d.month}';
    } catch (_) {
      return dateStr;
    }
  }
}
