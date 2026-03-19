import 'dart:convert';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';
import '../models/user_model.dart';
import '../models/schedule_model.dart';
import '../models/news_model.dart';
import '../models/grade_model.dart';
import '../models/notification_model.dart';
import '../models/assignment_model.dart';
import '../models/exam_schedule_model.dart';
import '../models/attendance_model.dart';
import '../models/tuition_model.dart';

class ApiService {
  static const String baseUrl = kIsWeb 
      ? "http://localhost:5182/api" 
      : "http://10.0.2.2:5182/api";

  Future<void> _saveCache(String key, dynamic data) async {
    try {
      final prefs = await SharedPreferences.getInstance();
      await prefs.setString(key, jsonEncode(data));
    } catch (e) {
      debugPrint("Error saving cache: $e");
    }
  }

  Future<dynamic> _getCache(String key) async {
    try {
      final prefs = await SharedPreferences.getInstance();
      final cachedData = prefs.getString(key);
      if (cachedData != null) {
        return jsonDecode(cachedData);
      }
    } catch (e) {
      debugPrint("Error getting cache: $e");
    }
    return null;
  }

  Future<Map<String, dynamic>> login(String phone, String password) async {
    try {
      final response = await http.post(
        Uri.parse("$baseUrl/auth/login"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode({"phone": phone, "password": password}),
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        return jsonDecode(response.body);
      } else {
        return {"success": false, "message": "Lỗi Server (${response.statusCode})"};
      }
    } catch (e) {
      rethrow;
    }
  }

  // ===== Assignments alias for student =====
  Future<List<AssignmentModel>> getAssignmentsForStudent(int userId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/assignment/student/$userId"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => AssignmentModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) {
      return [];
    }
  }

  Future<List<ScheduleModel>> getScheduleByWeek(int userId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/schedule/user/$userId/week"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => ScheduleModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  Future<List<ScheduleModel>> getTeacherScheduleByWeek(int teacherId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/schedule/teacher/$teacherId/week"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => ScheduleModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  Future<List<ScheduleModel>> getTeacherScheduleByDate(int teacherId, String date) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/schedule/teacher/$teacherId/date/$date"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => ScheduleModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  Future<List<ScheduleModel>> getScheduleByDate(int userId, String date) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/schedule/user/$userId/date/$date"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => ScheduleModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  Future<List<GradeModel>> getGrades(int userId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/grade/user/$userId"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => GradeModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  // ===== ATTENDANCE =====
  Future<List<AttendanceModel>> getAttendance(int userId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/attendance/user/$userId")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) {
        List data = jsonDecode(r.body);
        return data.map((e) => AttendanceModel.fromJson(e)).toList();
      }
    } catch (e) { debugPrint('getAttendance: $e'); }
    return [];
  }

  Future<AttendanceSummaryModel?> getAttendanceSummary(int userId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/attendance/user/$userId/summary")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) {
        return AttendanceSummaryModel.fromJson(jsonDecode(r.body));
      }
    } catch (e) { debugPrint('getAttendanceSummary: $e'); }
    return null;
  }

  // ===== TUITION =====
  Future<TuitionSummaryModel?> getTuitionSummary(int userId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/tuition/user/$userId")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) {
        return TuitionSummaryModel.fromJson(jsonDecode(r.body));
      }
    } catch (e) { debugPrint('getTuitionSummary: $e'); }
    return null;
  }

  Future<Map<String, dynamic>> payTuition(int paymentId, double amount, String method) async {
    try {
      final response = await http.post(
        Uri.parse("$baseUrl/tuition/$paymentId/pay"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode({"amount": amount, "paymentMethod": method}),
      ).timeout(const Duration(seconds: 10));
      if (response.statusCode == 200) {
        return jsonDecode(response.body);
      }
      return {"error": "Payment failed"};
    } catch (e) {
      return {"error": e.toString()};
    }
  }

  // ===== TEACHER - Attendance =====
  Future<List<dynamic>> getTeacherSchedules(int teacherId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/attendance/teacher/$teacherId/schedules")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getTeacherSchedules: $e'); }
    return [];
  }

  Future<List<dynamic>> getStudentsForSchedule(int scheduleId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/attendance/schedule/$scheduleId/students")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) {
        final data = jsonDecode(r.body);
        return data['students'] ?? data;
      }
    } catch (e) { debugPrint('getStudentsForSchedule: $e'); }
    return [];
  }

  Future<bool> bulkMarkAttendance(int scheduleId, List<Map<String, dynamic>> items) async {
    try {
      final r = await http.post(
        Uri.parse("$baseUrl/attendance/schedule/$scheduleId/bulk-mark"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode(items),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  // ===== TEACHER - Grades =====
  Future<List<dynamic>> getClassGrades(int classId, int subjectId, int semesterId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/grade/class/$classId/subject/$subjectId/semester/$semesterId")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getClassGrades: $e'); }
    return [];
  }

  Future<bool> updateGrade(int gradeId, double? score) async {
    try {
      final r = await http.put(
        Uri.parse("$baseUrl/grade/$gradeId"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode({"averageScore": score}),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  Future<bool> createGrade(int userId, int subjectId, int semesterId, double? score) async {
    try {
      final r = await http.post(
        Uri.parse("$baseUrl/grade"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode({"userId": userId, "subjectId": subjectId, "semesterId": semesterId, "averageScore": score}),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  // ===== TEACHER - Assignment =====
  Future<List<AssignmentModel>> getAssignmentsByTeacher(int teacherId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/assignment/teacher/$teacherId"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => AssignmentModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  Future<bool> createAssignment({required String title, String? description, required int subjectId, required int classId, required int teacherId, DateTime? dueDate}) async {
    try {
      final r = await http.post(
        Uri.parse("$baseUrl/assignment"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode({
          "title": title, "description": description,
          "subjectId": subjectId, "classId": classId, "teacherId": teacherId,
          "dueDate": dueDate != null ? "${dueDate.year}-${dueDate.month.toString().padLeft(2,'0')}-${dueDate.day.toString().padLeft(2,'0')}" : null,
        }),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200 || r.statusCode == 201;
    } catch (e) { return false; }
  }

  Future<bool> deleteAssignment(int id) async {
    try {
      final r = await http.delete(Uri.parse("$baseUrl/assignment/$id")).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  // ===== Shared - Class & Subjects =====
  Future<List<dynamic>> getClasses() async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/class")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getClasses: $e'); }
    return [];
  }

  Future<List<dynamic>> getClassStudents(int classId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/class/$classId/students")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getClassStudents: $e'); }
    return [];
  }

  Future<List<dynamic>> getSemesters() async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/grade/semesters")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getSemesters: $e'); }
    return [];
  }

  Future<List<dynamic>> getSubjects() async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/subject")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getSubjects: $e'); }
    return [];
  }

  Future<List<NewsModel>> getLatestNews(int count) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/news/latest/$count"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => NewsModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) { return []; }
  }

  Future<int> getUnreadCount(int userId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/notification/unread-count/$userId"));
      if (response.statusCode == 200) {
        return jsonDecode(response.body) as int;
      }
      return 0;
    } catch (e) { return 0; }
  }

  // ===== NOTIFICATIONS =====
  Future<List<NotificationModel>> getNotifications(int userId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/notification/user/$userId"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => NotificationModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) {
      debugPrint("Error getNotifications: $e");
      return [];
    }
  }

  Future<bool> markNotificationRead(int notificationId) async {
    try {
      final response = await http.put(Uri.parse("$baseUrl/notification/$notificationId/read"));
      return response.statusCode == 200;
    } catch (e) {
      debugPrint("Error markNotificationRead: $e");
      return false;
    }
  }

  Future<bool> markAllNotificationsRead(int userId) async {
    try {
      final response = await http.put(Uri.parse("$baseUrl/notification/user/$userId/read-all"));
      return response.statusCode == 200;
    } catch (e) {
      debugPrint("Error markAllNotificationsRead: $e");
      return false;
    }
  }

  // ===== EXAM SCHEDULE =====
  Future<List<ExamScheduleModel>> getExamSchedulesForStudent(int userId) async {
    try {
      final response = await http.get(Uri.parse("$baseUrl/examschedule/student/$userId"));
      if (response.statusCode == 200) {
        List data = jsonDecode(response.body);
        return data.map((item) => ExamScheduleModel.fromJson(item)).toList();
      }
      return [];
    } catch (e) {
      debugPrint("Error getExamSchedulesForStudent: $e");
      return [];
    }
  }

  // ===== PARENT NEW =====
  Future<List<UserModel>> getParentChildren(int parentId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/parent/$parentId/children")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) {
        List data = jsonDecode(r.body);
        return data.map((e) => UserModel.fromJson(e)).toList();
      }
    } catch (e) { debugPrint('getParentChildren: $e'); }
    return [];
  }

  Future<Map<String, dynamic>?> getChildSummaryForParent(int parentId, int studentId) async {
    try {
      final r = await http.get(Uri.parse("$baseUrl/parent/$parentId/child/$studentId/summary")).timeout(const Duration(seconds: 10));
      if (r.statusCode == 200) return jsonDecode(r.body);
    } catch (e) { debugPrint('getChildSummaryForParent: $e'); }
    return null;
  }
}

