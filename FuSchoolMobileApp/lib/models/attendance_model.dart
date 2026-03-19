class AttendanceModel {
  final int attendanceId;
  final String? status; // Present, Absent, Late, Excused
  final String? note;
  final DateTime? updateTime;
  final String date; // DateOnly from API as string
  final String? room;
  final String? subjectName;
  final String? subjectCode;
  final String? startTime;
  final String? endTime;

  AttendanceModel({
    required this.attendanceId,
    this.status,
    this.note,
    this.updateTime,
    required this.date,
    this.room,
    this.subjectName,
    this.subjectCode,
    this.startTime,
    this.endTime,
  });

  factory AttendanceModel.fromJson(Map<String, dynamic> json) {
    return AttendanceModel(
      attendanceId: json['attendanceId'],
      status: json['status'],
      note: json['note'],
      updateTime: json['updateTime'] != null ? DateTime.tryParse(json['updateTime']) : null,
      date: json['date'] ?? '',
      room: json['room'],
      subjectName: json['subject']?['subjectName'],
      subjectCode: json['subject']?['subjectCode'],
      startTime: json['slot']?['startTime'],
      endTime: json['slot']?['endTime'],
    );
  }

  String get statusLabel {
    switch (status) {
      case 'Present': return 'Có mặt';
      case 'Absent':  return 'Vắng mặt';
      case 'Late':    return 'Đi trễ';
      case 'Excused': return 'Vắng phép';
      default:        return status ?? '---';
    }
  }
}

class AttendanceSummaryModel {
  final int total;
  final int present;
  final int absent;
  final int late;
  final int excused;
  final double attendanceRate;

  AttendanceSummaryModel({
    required this.total,
    required this.present,
    required this.absent,
    required this.late,
    required this.excused,
    required this.attendanceRate,
  });

  factory AttendanceSummaryModel.fromJson(Map<String, dynamic> json) {
    return AttendanceSummaryModel(
      total: json['total'] ?? 0,
      present: json['present'] ?? 0,
      absent: json['absent'] ?? 0,
      late: json['late'] ?? 0,
      excused: json['excused'] ?? 0,
      attendanceRate: (json['attendanceRate'] ?? 0).toDouble(),
    );
  }
}
