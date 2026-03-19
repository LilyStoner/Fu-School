class ScheduleModel {
  final int scheduleId;
  final String date;
  final String? room; // Đổi thành String? vì học Online có thể không có phòng
  final bool isOnline;
  final String? meetUrl;
  final SubjectModel subject;
  final SlotModel slot;
  final String? studentName;
  final int? classId;
  final String? className;

  ScheduleModel({
    required this.scheduleId,
    required this.date,
    this.room,
    required this.isOnline,
    this.meetUrl,
    required this.subject,
    required this.slot,
    this.studentName,
    this.classId,
    this.className,
  });

  factory ScheduleModel.fromJson(Map<String, dynamic> json) {
    return ScheduleModel(
      scheduleId: json['scheduleId'],
      date: json['date'],
      room: json['room'], // Sẽ tự động nhận null nếu Server trả về null
      isOnline: json['isOnline'],
      meetUrl: json['meetUrl'],
      subject: SubjectModel.fromJson(json['subject']),
      slot: SlotModel.fromJson(json['slot']),
      studentName: json['studentName'],
      classId: json['classId'],
      className: json['className'],
    );
  }
}

class SubjectModel {
  final int subjectId;
  final String subjectCode;
  final String subjectName;

  SubjectModel({
    required this.subjectId,
    required this.subjectCode,
    required this.subjectName,
  });

  factory SubjectModel.fromJson(Map<String, dynamic> json) {
    return SubjectModel(
      subjectId: json['subjectId'],
      subjectCode: json['subjectCode'],
      subjectName: json['subjectName'],
    );
  }
}

class SlotModel {
  final int slotId;
  final String startTime;
  final String endTime;

  SlotModel({
    required this.slotId,
    required this.startTime,
    required this.endTime,
  });

  factory SlotModel.fromJson(Map<String, dynamic> json) {
    return SlotModel(
      slotId: json['slotId'],
      startTime: json['startTime'],
      endTime: json['endTime'],
    );
  }
}
