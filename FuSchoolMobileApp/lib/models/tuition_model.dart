class TuitionModel {
  final int paymentId;
  final double amount;
  final double? paidAmount;
  final String status; // Unpaid, Partial, Paid, Overdue
  final String? paymentMethod;
  final String? transactionCode;
  final String? dueDate;
  final String? paidDate;
  final String? note;
  final String? semesterName;

  TuitionModel({
    required this.paymentId,
    required this.amount,
    this.paidAmount,
    required this.status,
    this.paymentMethod,
    this.transactionCode,
    this.dueDate,
    this.paidDate,
    this.note,
    this.semesterName,
  });

  factory TuitionModel.fromJson(Map<String, dynamic> json) {
    return TuitionModel(
      paymentId: json['paymentId'],
      amount: (json['amount'] ?? 0).toDouble(),
      paidAmount: json['paidAmount']?.toDouble(),
      status: json['status'] ?? 'Unpaid',
      paymentMethod: json['paymentMethod'],
      transactionCode: json['transactionCode'],
      dueDate: json['dueDate'],
      paidDate: json['paidDate'],
      note: json['note'],
      semesterName: json['semester']?['semesterName'],
    );
  }

  double get remainingAmount => amount - (paidAmount ?? 0);
  bool get isPaid => status == 'Paid';
  bool get isOverdue => status == 'Overdue';
  bool get isPartial => status == 'Partial';
}

class TuitionSummaryModel {
  final double totalAmount;
  final double totalPaid;
  final double totalRemaining;
  final int paidCount;
  final int unpaidCount;
  final int overdueCount;
  final List<TuitionModel> payments;

  TuitionSummaryModel({
    required this.totalAmount,
    required this.totalPaid,
    required this.totalRemaining,
    required this.paidCount,
    required this.unpaidCount,
    required this.overdueCount,
    required this.payments,
  });

  factory TuitionSummaryModel.fromJson(Map<String, dynamic> json) {
    return TuitionSummaryModel(
      totalAmount: (json['totalAmount'] ?? 0).toDouble(),
      totalPaid: (json['totalPaid'] ?? 0).toDouble(),
      totalRemaining: (json['totalRemaining'] ?? 0).toDouble(),
      paidCount: json['paidCount'] ?? 0,
      unpaidCount: json['unpaidCount'] ?? 0,
      overdueCount: json['overdueCount'] ?? 0,
      payments: (json['payments'] as List? ?? [])
          .map((e) => TuitionModel.fromJson(e))
          .toList(),
    );
  }
}
