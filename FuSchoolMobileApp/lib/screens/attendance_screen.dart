import 'package:flutter/material.dart';
import '../models/attendance_model.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class AttendanceScreen extends StatefulWidget {
  final UserModel user;
  const AttendanceScreen({super.key, required this.user});

  @override
  State<AttendanceScreen> createState() => _AttendanceScreenState();
}

class _AttendanceScreenState extends State<AttendanceScreen> {
  final ApiService _api = ApiService();
  List<AttendanceModel> _records = [];
  AttendanceSummaryModel? _summary;
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final results = await Future.wait([
      _api.getAttendance(widget.user.userId),
      _api.getAttendanceSummary(widget.user.userId),
    ]);
    setState(() {
      _records = results[0] as List<AttendanceModel>;
      _summary = results[1] as AttendanceSummaryModel;
      _loading = false;
    });
  }

  Color _statusColor(String? status) {
    switch (status) {
      case 'Present': return Colors.green;
      case 'Absent':  return Colors.red;
      case 'Late':    return Colors.orange;
      case 'Excused': return Colors.blue;
      default:        return Colors.grey;
    }
  }

  IconData _statusIcon(String? status) {
    switch (status) {
      case 'Present': return Icons.check_circle;
      case 'Absent':  return Icons.cancel;
      case 'Late':    return Icons.watch_later;
      case 'Excused': return Icons.info;
      default:        return Icons.help;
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
              onRefresh: _load,
              child: ListView(
                padding: const EdgeInsets.all(12),
                children: [
                  // Summary Card
                  if (_summary != null) _buildSummaryCard(_summary!),
                  const SizedBox(height: 16),
                  // Records
                  if (_records.isEmpty)
                    const Center(
                      child: Padding(
                        padding: EdgeInsets.all(32),
                        child: Column(
                          children: [
                            Icon(Icons.event_available, size: 64, color: Colors.grey),
                            SizedBox(height: 12),
                            Text('Chưa có dữ liệu điểm danh', style: TextStyle(color: Colors.grey)),
                          ],
                        ),
                      ),
                    )
                  else ...[
                    Text('Lịch sử điểm danh (${_records.length} buổi)',
                        style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 15)),
                    const SizedBox(height: 8),
                    ..._records.map((r) => _buildRecord(r)),
                  ],
                ],
              ),
            ),
    );
  }

  Widget _buildSummaryCard(AttendanceSummaryModel s) {
    final rate = s.attendanceRate;
    final rateColor = rate >= 90 ? Colors.green : rate >= 80 ? Colors.orange : Colors.red;

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(16),
        boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.05), blurRadius: 8)],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              const Text('Tổng quan điểm danh', style: TextStyle(fontWeight: FontWeight.bold, fontSize: 16)),
              const Spacer(),
              // Rate circle
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 6),
                decoration: BoxDecoration(color: rateColor.withOpacity(0.1), borderRadius: BorderRadius.circular(20)),
                child: Text('${rate.toStringAsFixed(1)}%',
                    style: TextStyle(color: rateColor, fontWeight: FontWeight.bold, fontSize: 18)),
              ),
            ],
          ),
          const SizedBox(height: 12),
          // Progress bar
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: LinearProgressIndicator(
              value: rate / 100,
              minHeight: 8,
              backgroundColor: Colors.grey.shade200,
              color: rateColor,
            ),
          ),
          const SizedBox(height: 14),
          // Stats row
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceAround,
            children: [
              _statBox('Có mặt', s.present, Colors.green),
              _statBox('Đi trễ', s.late, Colors.orange),
              _statBox('Vắng phép', s.excused, Colors.blue),
              _statBox('Vắng', s.absent, Colors.red),
            ],
          ),
          if (rate < 80)
            Container(
              margin: const EdgeInsets.only(top: 12),
              padding: const EdgeInsets.all(10),
              decoration: BoxDecoration(
                color: Colors.red.shade50,
                borderRadius: BorderRadius.circular(8),
                border: Border.all(color: Colors.red.shade200),
              ),
              child: Row(
                children: [
                  const Icon(Icons.warning, color: Colors.red, size: 16),
                  const SizedBox(width: 8),
                  Expanded(child: Text('Tỷ lệ chuyên cần thấp hơn mức yêu cầu (80%)!',
                      style: TextStyle(color: Colors.red.shade700, fontSize: 12))),
                ],
              ),
            ),
        ],
      ),
    );
  }

  Widget _statBox(String label, int count, Color color) {
    return Column(
      children: [
        Text('$count', style: TextStyle(fontSize: 20, fontWeight: FontWeight.bold, color: color)),
        Text(label, style: const TextStyle(fontSize: 11, color: Colors.grey)),
      ],
    );
  }

  Widget _buildRecord(AttendanceModel r) {
    final color = _statusColor(r.status);
    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(12),
        border: Border(left: BorderSide(color: color, width: 4)),
        boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.04), blurRadius: 4)],
      ),
      child: ListTile(
        dense: true,
        leading: Icon(_statusIcon(r.status), color: color, size: 22),
        title: Text(r.subjectName ?? 'Môn học', style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13)),
        subtitle: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(_formatDate(r.date), style: const TextStyle(fontSize: 11, color: Colors.grey)),
            if (r.startTime != null)
              Text('Tiết: ${r.startTime} - ${r.endTime}', style: const TextStyle(fontSize: 11, color: Colors.grey)),
            if (r.note != null)
              Text(r.note!, style: TextStyle(fontSize: 11, color: color, fontStyle: FontStyle.italic)),
          ],
        ),
        trailing: Container(
          padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 4),
          decoration: BoxDecoration(
            color: color.withOpacity(0.1),
            borderRadius: BorderRadius.circular(8),
          ),
          child: Text(r.statusLabel, style: TextStyle(fontSize: 11, color: color, fontWeight: FontWeight.bold)),
        ),
      ),
    );
  }

  String _formatDate(String d) {
    try {
      final dt = DateTime.parse(d);
      const days = ['Thứ 2', 'Thứ 3', 'Thứ 4', 'Thứ 5', 'Thứ 6', 'Thứ 7', 'CN'];
      final dayStr = days[dt.weekday - 1];
      return '$dayStr, ${dt.day}/${dt.month}/${dt.year}';
    } catch (_) {
      return d;
    }
  }
}
