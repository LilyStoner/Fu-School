class AssignmentModel {
  final int assignmentId;
  final String title;
  final String? description;
  final String? dueDate;
  final String createdAt;
  final String? subjectName;
  final String? subjectCode;
  final String? teacherName;

  AssignmentModel({
    required this.assignmentId,
    required this.title,
    this.description,
    this.dueDate,
    required this.createdAt,
    this.subjectName,
    this.subjectCode,
    this.teacherName,
  });

  factory AssignmentModel.fromJson(Map<String, dynamic> json) {
    return AssignmentModel(
      assignmentId: json['assignmentId'],
      title: json['title'],
      description: json['description'],
      dueDate: json['dueDate'],
      createdAt: json['createdAt'],
      subjectName: json['subject']?['subjectName'],
      subjectCode: json['subject']?['subjectCode'],
      teacherName: json['teacherName'],
    );
  }

  bool get isOverdue {
    if (dueDate == null) return false;
    return DateTime.tryParse(dueDate!)?.isBefore(DateTime.now()) ?? false;
  }
}
