import 'package:flutter/material.dart';
import '../models/tuition_model.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class TuitionScreen extends StatefulWidget {
  final UserModel user;
  const TuitionScreen({super.key, required this.user});

  @override
  State<TuitionScreen> createState() => _TuitionScreenState();
}

class _TuitionScreenState extends State<TuitionScreen> {
  final ApiService _api = ApiService();
  TuitionSummaryModel? _summary;
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    final data = await _api.getTuitionSummary(widget.user.userId);
    setState(() {
      _summary = data;
      _loading = false;
    });
  }

  Color _statusColor(String status) {
    switch (status) {
      case 'Paid':    return Colors.green;
      case 'Partial': return Colors.orange;
      case 'Unpaid':  return Colors.red;
      case 'Overdue': return Colors.red.shade800;
      default:        return Colors.grey;
    }
  }

  String _statusLabel(String status) {
    switch (status) {
      case 'Paid':    return 'Đã nộp';
      case 'Partial': return 'Nộp một phần';
      case 'Unpaid':  return 'Chưa nộp';
      case 'Overdue': return 'Quá hạn';
      default:        return status;
    }
  }

  String _paymentMethodLabel(String? method) {
    switch (method) {
      case 'Cash':         return 'Tiền mặt';
      case 'BankTransfer': return 'Chuyển khoản';
      case 'VNPay':        return 'VNPay';
      case 'MoMo':         return 'MoMo';
      default:             return method ?? '---';
    }
  }

  String _formatMoney(double amount) {
    return '${amount.toStringAsFixed(0).replaceAllMapped(RegExp(r'(\d{1,3})(?=(\d{3})+(?!\d))'), (m) => '${m[1]}.')}đ';
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Học phí', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF1A237E),
        foregroundColor: Colors.white,
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _summary == null
              ? const Center(child: Text('Không có dữ liệu học phí'))
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.all(12),
                    children: [
                      _buildSummaryCard(),
                      const SizedBox(height: 16),
                      Text('Chi tiết theo học kỳ (${_summary!.payments.length})',
                          style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 15)),
                      const SizedBox(height: 8),
                      ..._summary!.payments.map((p) => _buildPaymentCard(p)),
                    ],
                  ),
                ),
    );
  }

  Widget _buildSummaryCard() {
    final s = _summary!;
    final paidRatio = s.totalAmount > 0 ? s.totalPaid / s.totalAmount : 0.0;

    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        gradient: const LinearGradient(
          colors: [Color(0xFF283593), Color(0xFF3949AB)],
          begin: Alignment.topLeft,
          end: Alignment.bottomRight,
        ),
        borderRadius: BorderRadius.circular(16),
        boxShadow: [BoxShadow(color: Colors.indigo.withOpacity(0.3), blurRadius: 12, offset: const Offset(0, 4))],
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          const Text('Tổng quan học phí', style: TextStyle(color: Colors.white70, fontSize: 13)),
          const SizedBox(height: 8),
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              _moneyBlock('Tổng HF', s.totalAmount, Colors.white),
              _moneyBlock('Đã nộp', s.totalPaid, Colors.greenAccent),
              _moneyBlock('Còn lại', s.totalRemaining, s.totalRemaining > 0 ? Colors.orangeAccent : Colors.greenAccent),
            ],
          ),
          const SizedBox(height: 14),
          ClipRRect(
            borderRadius: BorderRadius.circular(4),
            child: LinearProgressIndicator(
              value: paidRatio,
              minHeight: 8,
              backgroundColor: Colors.white24,
              valueColor: AlwaysStoppedAnimation<Color>(
                paidRatio >= 1.0 ? Colors.greenAccent : Colors.orangeAccent,
              ),
            ),
          ),
          const SizedBox(height: 8),
          Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text('${(paidRatio * 100).toStringAsFixed(0)}% đã thanh toán',
                  style: const TextStyle(color: Colors.white70, fontSize: 12)),
              if (s.overdueCount > 0)
                Container(
                  padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 3),
                  decoration: BoxDecoration(color: Colors.red.shade400, borderRadius: BorderRadius.circular(8)),
                  child: Text('${s.overdueCount} kỳ quá hạn',
                      style: const TextStyle(color: Colors.white, fontSize: 11, fontWeight: FontWeight.bold)),
                ),
            ],
          ),
        ],
      ),
    );
  }

  Widget _moneyBlock(String label, double amount, Color color) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(label, style: const TextStyle(color: Colors.white60, fontSize: 11)),
        const SizedBox(height: 2),
        Text(_formatMoney(amount), style: TextStyle(color: color, fontWeight: FontWeight.bold, fontSize: 15)),
      ],
    );
  }

  Widget _buildPaymentCard(TuitionModel p) {
    final statusColor = _statusColor(p.status);
    return GestureDetector(
      onTap: () => _showDetail(p),
      child: Container(
        margin: const EdgeInsets.only(bottom: 10),
        decoration: BoxDecoration(
          color: Colors.white,
          borderRadius: BorderRadius.circular(12),
          border: p.isPaid ? null : Border.all(color: statusColor.withOpacity(0.3)),
          boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.04), blurRadius: 4)],
        ),
        child: Padding(
          padding: const EdgeInsets.all(14),
          child: Row(
            children: [
              // Status icon
              Container(
                padding: const EdgeInsets.all(10),
                decoration: BoxDecoration(
                  color: statusColor.withOpacity(0.1),
                  shape: BoxShape.circle,
                ),
                child: Icon(
                  p.isPaid ? Icons.check_circle : p.isOverdue ? Icons.error : Icons.pending,
                  color: statusColor,
                  size: 22,
                ),
              ),
              const SizedBox(width: 12),
              // Semester info
              Expanded(
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      _shortSemesterName(p.semesterName),
                      style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 14),
                    ),
                    const SizedBox(height: 4),
                    Text(_formatMoney(p.amount),
                        style: const TextStyle(color: Colors.grey, fontSize: 12)),
                    if (p.dueDate != null)
                      Text('Hạn: ${_formatDate(p.dueDate!)}',
                          style: TextStyle(fontSize: 11, color: p.isOverdue ? Colors.red : Colors.grey)),
                  ],
                ),
              ),
              // Status badge
              Column(
                crossAxisAlignment: CrossAxisAlignment.end,
                children: [
                  Container(
                    padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 4),
                    decoration: BoxDecoration(
                      color: statusColor.withOpacity(0.1),
                      borderRadius: BorderRadius.circular(8),
                      border: Border.all(color: statusColor.withOpacity(0.3)),
                    ),
                    child: Text(_statusLabel(p.status),
                        style: TextStyle(color: statusColor, fontWeight: FontWeight.bold, fontSize: 11)),
                  ),
                  if (p.isPartial) ...[
                    const SizedBox(height: 4),
                    Text('Còn ${_formatMoney(p.remainingAmount)}',
                        style: TextStyle(color: Colors.orange.shade700, fontSize: 11)),
                  ],
                ],
              ),
            ],
          ),
        ),
      ),
    );
  }

  void _showDetail(TuitionModel p) {
    showModalBottomSheet(
      context: context,
      isScrollControlled: true,
      shape: const RoundedRectangleBorder(borderRadius: BorderRadius.vertical(top: Radius.circular(20))),
      builder: (_) => DraggableScrollableSheet(
        initialChildSize: 0.55,
        maxChildSize: 0.9,
        minChildSize: 0.35,
        expand: false,
        builder: (_, ctrl) => ListView(controller: ctrl, padding: const EdgeInsets.all(20), children: [
          Center(child: Container(width: 40, height: 4, decoration: BoxDecoration(color: Colors.grey.shade300, borderRadius: BorderRadius.circular(2)))),
          const SizedBox(height: 16),
          Text(_shortSemesterName(p.semesterName), style: const TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
          const SizedBox(height: 4),
          Text(_statusLabel(p.status),
            style: TextStyle(color: _statusColor(p.status), fontWeight: FontWeight.bold)),
          const Divider(height: 24),
          _detailRow('Học phí', _formatMoney(p.amount)),
          _detailRow('Đã nộp', _formatMoney(p.paidAmount ?? 0)),
          _detailRow('Còn lại', _formatMoney(p.remainingAmount), bold: p.remainingAmount > 0),
          if (p.dueDate != null) _detailRow('Hạn nộp', _formatDate(p.dueDate!)),
          if (p.paidDate != null) _detailRow('Ngày nộp', _formatDate(p.paidDate!)),
          if (p.paymentMethod != null) _detailRow('Hình thức', _paymentMethodLabel(p.paymentMethod)),
          if (p.transactionCode != null) _detailRow('Mã GD', p.transactionCode!),
          if (p.note != null) ...[
            const Divider(height: 20),
            Text('Ghi chú:', style: TextStyle(fontWeight: FontWeight.bold, color: Colors.grey.shade700)),
            const SizedBox(height: 4),
            Text(p.note!, style: const TextStyle(fontStyle: FontStyle.italic)),
          ],
        ]),
      ),
    );
  }

  Widget _detailRow(String label, String value, {bool bold = false}) {
    return Padding(
      padding: const EdgeInsets.symmetric(vertical: 6),
      child: Row(
        children: [
          Text(label, style: const TextStyle(color: Colors.grey, fontSize: 13)),
          const Spacer(),
          Text(value, style: TextStyle(fontWeight: bold ? FontWeight.bold : FontWeight.normal, fontSize: 13)),
        ],
      ),
    );
  }

  String _shortSemesterName(String? name) {
    if (name == null) return 'Học kỳ';
    // "Hoc ky 1 (2024-2025) - Lop 12" → "HK1 2024-2025 (Lớp 12)"
    final regex = RegExp(r'Hoc ky (\d).*?(\d{4}-\d{4}).*?Lop (\d+)');
    final m = regex.firstMatch(name);
    if (m != null) return 'Học kỳ ${m[1]} - ${m[2]} (Lớp ${m[3]})';
    return name;
  }

  String _formatDate(String d) {
    try {
      final dt = DateTime.parse(d);
      return '${dt.day.toString().padLeft(2, '0')}/${dt.month.toString().padLeft(2, '0')}/${dt.year}';
    } catch (_) {
      return d;
    }
  }
}
