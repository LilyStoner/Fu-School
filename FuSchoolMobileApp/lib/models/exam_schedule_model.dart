class ExamScheduleModel {
  final int examScheduleId;
  final String examDate;
  final String? room;
  final String? examType;
  final String? className;
  final String? subjectName;
  final String? subjectCode;
  final String? startTime;
  final String? endTime;

  ExamScheduleModel({
    required this.examScheduleId,
    required this.examDate,
    this.room,
    this.examType,
    this.className,
    this.subjectName,
    this.subjectCode,
    this.startTime,
    this.endTime,
  });

  factory ExamScheduleModel.fromJson(Map<String, dynamic> json) {
    return ExamScheduleModel(
      examScheduleId: json['examScheduleId'],
      examDate: json['examDate'],
      room: json['room'],
      examType: json['examType'],
      className: json['className'],
      subjectName: json['subject']?['subjectName'],
      subjectCode: json['subject']?['subjectCode'],
      startTime: json['slot']?['startTime'],
      endTime: json['slot']?['endTime'],
    );
  }

  DateTime get parsedDate => DateTime.tryParse(examDate) ?? DateTime.now();

  bool get isUpcoming => parsedDate.isAfter(DateTime.now());

  String get examTypeLabel {
    switch (examType) {
      case '15-minute': return 'Kiểm tra 15 phút';
      case '45-minute': return 'Kiểm tra 1 tiết';
      case 'Semester': return 'Thi học kỳ';
      default: return examType ?? 'Kiểm tra';
    }
  }
}
