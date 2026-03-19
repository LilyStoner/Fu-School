class GradeModel {
  final int gradeId;
  final double? averageScore; // Đổi thành double? để chấp nhận null
  final String status;
  final GradeSubjectModel subject;
  final SemesterModel semester;

  GradeModel({
    required this.gradeId,
    this.averageScore,
    required this.status,
    required this.subject,
    required this.semester,
  });

  factory GradeModel.fromJson(Map<String, dynamic> json) {
    return GradeModel(
      gradeId: json['gradeId'],
      // Kiểm tra null trước khi gọi toDouble()
      averageScore: json['averageScore'] != null ? json['averageScore'].toDouble() : null,
      status: json['status'],
      subject: GradeSubjectModel.fromJson(json['subject']),
      semester: SemesterModel.fromJson(json['semester']),
    );
  }
}

class GradeSubjectModel {
  final String subjectCode;
  final String subjectName;

  GradeSubjectModel({required this.subjectCode, required this.subjectName});

  factory GradeSubjectModel.fromJson(Map<String, dynamic> json) {
    return GradeSubjectModel(
      subjectCode: json['subjectCode'],
      subjectName: json['subjectName'],
    );
  }
}

class SemesterModel {
  final int semesterId;
  final String semesterName;

  SemesterModel({required this.semesterId, required this.semesterName});

  factory SemesterModel.fromJson(Map<String, dynamic> json) {
    return SemesterModel(
      semesterId: json['semesterId'],
      semesterName: json['semesterName'],
    );
  }
}
