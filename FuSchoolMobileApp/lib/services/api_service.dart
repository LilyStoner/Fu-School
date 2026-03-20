import 'dart:convert';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;
import '../models/user_model.dart';
import '../models/schedule_model.dart';
import '../models/news_model.dart';
import '../models/grade_model.dart';
import '../models/notification_model.dart';
import '../models/assignment_model.dart';
import '../models/exam_schedule_model.dart';
import '../models/attendance_model.dart';
import '../models/tuition_model.dart';
import 'local_storage_service.dart';
import 'connectivity_service.dart';

class ApiService {
  static const String baseUrl = kIsWeb 
      ? "http://localhost:5182/api" 
      : "http://10.0.2.2:5182/api";
  static const String _tokenKey = "auth_token";
  
  final LocalStorageService _storage = LocalStorageService();
  final ConnectivityService _connectivity = ConnectivityService();

  ApiService() {
    _storage.init();
  }

  Future<void> saveAuthToken(String token) async {
    await _storage.save(_tokenKey, token);
  }

  String? getAuthToken() {
    return _storage.get<String>(_tokenKey, null);
  }

  Future<void> clearAuthToken() async {
    await _storage.delete(_tokenKey);
  }

  Future<Map<String, String>> _buildHeaders({bool withJsonContentType = false}) async {
    final headers = <String, String>{};
    if (withJsonContentType) {
      headers["Content-Type"] = "application/json";
    }

    final token = getAuthToken();
    if (token != null && token.isNotEmpty) {
      headers["Authorization"] = "Bearer $token";
    }

    return headers;
  }

  // Helper method to get data with cache support
  Future<T?> _getWithCache<T>(
    String url,
    String cacheKey,
    T Function(dynamic)? fromJson,
  ) async {
    final isOnline = await _connectivity.isOnline();

    if (isOnline) {
      try {
        final response = await http
            .get(Uri.parse(url), headers: await _buildHeaders())
            .timeout(const Duration(seconds: 10));
        
        if (response.statusCode == 200) {
          final data = jsonDecode(response.body);
          // Cache the successful response
          await _storage.save(cacheKey, data);
          return fromJson?.call(data) ?? data as T;
        }
      } catch (e) {
        debugPrint('API Error for $url: $e');
        // Fall back to cache on error
      }
    }

    // Return cached data if offline or API failed
    if (_storage.exists(cacheKey)) {
      final cached = _storage.getRaw(cacheKey);
      return fromJson?.call(cached) ?? cached as T;
    }

    return null;
  }

  // Helper method for list responses with cache
  Future<List<T>> _getListWithCache<T>(
    String url,
    String cacheKey,
    T Function(dynamic)? fromJson,
  ) async {
    final isOnline = await _connectivity.isOnline();

    if (isOnline) {
      try {
        final response = await http
            .get(Uri.parse(url), headers: await _buildHeaders())
            .timeout(const Duration(seconds: 10));

        if (response.statusCode == 200) {
          final List data = jsonDecode(response.body);
          // Cache the successful response
          await _storage.save(cacheKey, data);
          return data
              .map((item) => fromJson != null ? fromJson(item) : item as T)
              .toList();
        }
      } catch (e) {
        debugPrint('API Error for $url: $e');
        // Fall back to cache on error
      }
    }

    // Return cached data if offline or API failed
    if (_storage.exists(cacheKey)) {
      final cached = _storage.getRaw(cacheKey) as List?;
      if (cached != null) {
        return cached
            .map((item) => fromJson != null ? fromJson(item) : item as T)
            .toList();
      }
    }

    return [];
  }

  Future<Map<String, dynamic>> login(String phone, String password) async {
    try {
      final response = await http.post(
        Uri.parse("$baseUrl/auth/login"),
        headers: {"Content-Type": "application/json"},
        body: jsonEncode({"phone": phone, "password": password}),
      ).timeout(const Duration(seconds: 10));

      if (response.statusCode == 200) {
        final data = jsonDecode(response.body) as Map<String, dynamic>;
        final token = data['token'] ?? data['Token'];
        if (data['success'] == true && token is String && token.isNotEmpty) {
          await saveAuthToken(token);
        }
        return data;
      } else {
        return {"success": false, "message": "Lỗi Server (${response.statusCode})"};
      }
    } catch (e) {
      rethrow;
    }
  }

  // ===== Assignments alias for student =====
  Future<List<AssignmentModel>> getAssignmentsForStudent(int userId) async {
    return _getListWithCache(
      "$baseUrl/assignment/student/$userId",
      "assignments_student_$userId",
      (item) => AssignmentModel.fromJson(item),
    );
  }

  Future<List<ScheduleModel>> getScheduleByWeek(int userId) async {
    return _getListWithCache(
      "$baseUrl/schedule/user/$userId/week",
      "schedule_week_$userId",
      (item) => ScheduleModel.fromJson(item),
    );
  }

  Future<List<ScheduleModel>> getTeacherScheduleByWeek(int teacherId) async {
    return _getListWithCache(
      "$baseUrl/schedule/teacher/$teacherId/week",
      "schedule_teacher_week_$teacherId",
      (item) => ScheduleModel.fromJson(item),
    );
  }

  Future<List<ScheduleModel>> getTeacherScheduleByDate(int teacherId, String date) async {
    return _getListWithCache(
      "$baseUrl/schedule/teacher/$teacherId/date/$date",
      "schedule_teacher_date_${teacherId}_$date",
      (item) => ScheduleModel.fromJson(item),
    );
  }

  Future<List<ScheduleModel>> getScheduleByDate(int userId, String date) async {
    return _getListWithCache(
      "$baseUrl/schedule/user/$userId/date/$date",
      "schedule_date_${userId}_$date",
      (item) => ScheduleModel.fromJson(item),
    );
  }

  Future<List<GradeModel>> getGrades(int userId) async {
    return _getListWithCache(
      "$baseUrl/grade/user/$userId",
      "grades_$userId",
      (item) => GradeModel.fromJson(item),
    );
  }

  // ===== ATTENDANCE =====
  Future<List<AttendanceModel>> getAttendance(int userId) async {
    return _getListWithCache(
      "$baseUrl/attendance/user/$userId",
      "attendance_$userId",
      (item) => AttendanceModel.fromJson(item),
    );
  }

  Future<AttendanceSummaryModel?> getAttendanceSummary(int userId) async {
    return _getWithCache(
      "$baseUrl/attendance/user/$userId/summary",
      "attendance_summary_$userId",
      (data) => AttendanceSummaryModel.fromJson(data),
    );
  }

  // ===== TUITION =====
  Future<TuitionSummaryModel?> getTuitionSummary(int userId) async {
    return _getWithCache(
      "$baseUrl/tuition/user/$userId",
      "tuition_summary_$userId",
      (data) => TuitionSummaryModel.fromJson(data),
    );
  }

  Future<Map<String, dynamic>> payTuition(int paymentId, double amount, String method) async {
    try {
      final response = await http.post(
        Uri.parse("$baseUrl/tuition/$paymentId/pay"),
        headers: await _buildHeaders(withJsonContentType: true),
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
    return _getListWithCache(
      "$baseUrl/attendance/teacher/$teacherId/schedules",
      "teacher_schedules_$teacherId",
      null,
    );
  }

  Future<List<dynamic>> getStudentsForSchedule(int scheduleId) async {
    try {
      final isOnline = await _connectivity.isOnline();
      final cacheKey = "students_schedule_$scheduleId";

      if (isOnline) {
        try {
          final r = await http
              .get(
                Uri.parse("$baseUrl/attendance/schedule/$scheduleId/students"),
                headers: await _buildHeaders(),
              )
              .timeout(const Duration(seconds: 10));
          if (r.statusCode == 200) {
            final data = jsonDecode(r.body);
            final students = data['students'] ?? data;
            await _storage.save(cacheKey, students);
            return students;
          }
        } catch (e) {
          debugPrint('getStudentsForSchedule: $e');
        }
      }

      if (_storage.exists(cacheKey)) {
        return _storage.getRaw(cacheKey) ?? [];
      }

      return [];
    } catch (e) {
      debugPrint('getStudentsForSchedule: $e');
      return [];
    }
  }

  Future<bool> bulkMarkAttendance(int scheduleId, List<Map<String, dynamic>> items) async {
    try {
      final r = await http.post(
        Uri.parse("$baseUrl/attendance/schedule/$scheduleId/bulk-mark"),
        headers: await _buildHeaders(withJsonContentType: true),
        body: jsonEncode(items),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  // ===== TEACHER - Grades =====
  Future<List<dynamic>> getTeacherClassesForGrades(int teacherId) async {
    return _getListWithCache(
      "$baseUrl/grade/teacher/$teacherId/classes",
      "teacher_classes_grades_$teacherId",
      null,
    );
  }

  Future<List<dynamic>> getTeacherSubjectsForGrades(int teacherId, {int? classId}) async {
    try {
      final isOnline = await _connectivity.isOnline();
      final cacheKey = "teacher_subjects_grades_${teacherId}_$classId";

      if (isOnline) {
        try {
          final uri = Uri.parse("$baseUrl/grade/teacher/$teacherId/subjects").replace(
            queryParameters: {
              if (classId != null) 'classId': classId.toString(),
            },
          );
          final r = await http.get(uri, headers: await _buildHeaders()).timeout(const Duration(seconds: 10));
          if (r.statusCode == 200) {
            final data = jsonDecode(r.body);
            await _storage.save(cacheKey, data);
            return data;
          }
        } catch (e) {
          debugPrint('getTeacherSubjectsForGrades: $e');
        }
      }

      if (_storage.exists(cacheKey)) {
        return _storage.getRaw(cacheKey) ?? [];
      }

      return [];
    } catch (e) {
      debugPrint('getTeacherSubjectsForGrades: $e');
      return [];
    }
  }

  Future<List<dynamic>> getClassGrades(int classId, int subjectId, int semesterId) async {
    return _getListWithCache(
      "$baseUrl/grade/class/$classId/subject/$subjectId/semester/$semesterId",
      "class_grades_${classId}_${subjectId}_$semesterId",
      null,
    );
  }

  Future<bool> updateGrade(int gradeId, double? score) async {
    try {
      final r = await http.put(
        Uri.parse("$baseUrl/grade/$gradeId"),
        headers: await _buildHeaders(withJsonContentType: true),
        body: jsonEncode({"averageScore": score}),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  Future<bool> createGrade(int userId, int subjectId, int semesterId, double? score) async {
    try {
      final r = await http.post(
        Uri.parse("$baseUrl/grade"),
        headers: await _buildHeaders(withJsonContentType: true),
        body: jsonEncode({"userId": userId, "subjectId": subjectId, "semesterId": semesterId, "averageScore": score}),
      ).timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  Future<Map<String, dynamic>> bulkUpsertGrades({
    required int classId,
    required int subjectId,
    required int semesterId,
    required List<Map<String, dynamic>> items,
  }) async {
    try {
      final r = await http.post(
        Uri.parse("$baseUrl/grade/bulk-upsert"),
        headers: await _buildHeaders(withJsonContentType: true),
        body: jsonEncode({
          'classId': classId,
          'subjectId': subjectId,
          'semesterId': semesterId,
          'items': items,
        }),
      ).timeout(const Duration(seconds: 15));

      if (r.statusCode == 200) {
        final data = jsonDecode(r.body) as Map<String, dynamic>;
        return {
          'success': true,
          'created': data['created'] ?? 0,
          'updated': data['updated'] ?? 0,
          'total': data['total'] ?? items.length,
        };
      }

      return {
        'success': false,
        'message': 'Không thể lưu hàng loạt (${r.statusCode})',
      };
    } catch (e) {
      debugPrint('bulkUpsertGrades: $e');
      return {
        'success': false,
        'message': 'Lỗi kết nối khi lưu điểm hàng loạt',
      };
    }
  }

  // ===== TEACHER - Assignment =====
  Future<List<AssignmentModel>> getAssignmentsByTeacher(int teacherId) async {
    try {
      final response = await http.get(
        Uri.parse("$baseUrl/assignment/teacher/$teacherId"),
        headers: await _buildHeaders(),
      );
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
        headers: await _buildHeaders(withJsonContentType: true),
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
      final r = await http
          .delete(Uri.parse("$baseUrl/assignment/$id"), headers: await _buildHeaders())
          .timeout(const Duration(seconds: 10));
      return r.statusCode == 200;
    } catch (e) { return false; }
  }

  // ===== Shared - Class & Subjects =====
  Future<List<dynamic>> getClasses() async {
    return _getListWithCache(
      "$baseUrl/class",
      "classes",
      null,
    );
  }

  Future<List<dynamic>> getClassStudents(int classId) async {
    return _getListWithCache(
      "$baseUrl/class/$classId/students",
      "class_students_$classId",
      null,
    );
  }

  Future<List<UserModel>> getUsers({String? role, String? keyword}) async {
    try {
      final isOnline = await _connectivity.isOnline();
      final cacheKey = "users_${role}_$keyword";

      if (isOnline) {
        try {
          final uri = Uri.parse("$baseUrl/user").replace(
            queryParameters: {
              if (role != null && role.isNotEmpty) 'role': role,
              if (keyword != null && keyword.isNotEmpty) 'keyword': keyword,
            },
          );

          final r = await http.get(uri, headers: await _buildHeaders()).timeout(const Duration(seconds: 10));
          if (r.statusCode == 200) {
            final List data = jsonDecode(r.body);
            final result =
                data.map((e) => UserModel.fromJson(e)).toList();
            await _storage.save(cacheKey, data);
            return result;
          }
        } catch (e) {
          debugPrint('getUsers: $e');
        }
      }

      if (_storage.exists(cacheKey)) {
        final cached = _storage.getRaw(cacheKey) as List?;
        if (cached != null) {
          return cached.map((e) => UserModel.fromJson(e)).toList();
        }
      }

      return [];
    } catch (e) {
      debugPrint('getUsers: $e');
      return [];
    }
  }

  Future<List<dynamic>> getSemesters() async {
    return _getListWithCache(
      "$baseUrl/grade/semesters",
      "semesters",
      null,
    );
  }

  Future<List<dynamic>> getSubjects() async {
    return _getListWithCache(
      "$baseUrl/subject",
      "subjects",
      null,
    );
  }

  Future<List<NewsModel>> getLatestNews(int count) async {
    return _getListWithCache(
      "$baseUrl/news/latest/$count",
      "latest_news_$count",
      (item) => NewsModel.fromJson(item),
    );
  }

  Future<int> getUnreadCount(int userId) async {
    try {
      final response = await http.get(
        Uri.parse("$baseUrl/notification/unread-count/$userId"),
        headers: await _buildHeaders(),
      );
      if (response.statusCode == 200) {
        return jsonDecode(response.body) as int;
      }
      return 0;
    } catch (e) { return 0; }
  }

  // ===== NOTIFICATIONS =====
  Future<List<NotificationModel>> getNotifications(int userId, {bool unreadOnly = false}) async {
    return _getListWithCache(
      "$baseUrl/notification/user/$userId?unreadOnly=$unreadOnly",
      "notifications_${userId}_$unreadOnly",
      (item) => NotificationModel.fromJson(item),
    );
  }

  Future<bool> markNotificationRead(int notificationId) async {
    try {
      final response = await http.put(
        Uri.parse("$baseUrl/notification/$notificationId/read"),
        headers: await _buildHeaders(),
      );
      return response.statusCode == 200;
    } catch (e) {
      debugPrint("Error markNotificationRead: $e");
      return false;
    }
  }

  Future<bool> markAllNotificationsRead(int userId) async {
    try {
      final response = await http.put(
        Uri.parse("$baseUrl/notification/user/$userId/read-all"),
        headers: await _buildHeaders(),
      );
      return response.statusCode == 200;
    } catch (e) {
      debugPrint("Error markAllNotificationsRead: $e");
      return false;
    }
  }

  Future<Map<String, dynamic>> sendNotification(Map<String, dynamic> payload) async {
    try {
      final response = await http.post(
        Uri.parse("$baseUrl/notification/send"),
        headers: await _buildHeaders(withJsonContentType: true),
        body: jsonEncode(payload),
      );

      if (response.statusCode == 200) {
        final body = jsonDecode(response.body) as Map<String, dynamic>;
        return {
          'success': true,
          'createdCount': body['createdCount'] ?? 0,
          'targetScope': body['targetScope'],
          'recipientUserIds': body['recipientUserIds'] ?? [],
        };
      }

      return {
        'success': false,
        'message': 'Không thể gửi thông báo (${response.statusCode})',
      };
    } catch (e) {
      debugPrint("Error sendNotification: $e");
      return {
        'success': false,
        'message': 'Lỗi kết nối khi gửi thông báo',
      };
    }
  }

  // ===== EXAM SCHEDULE =====
  Future<List<ExamScheduleModel>> getExamSchedulesForStudent(int userId) async {
    try {
      final response = await http.get(
        Uri.parse("$baseUrl/examschedule/student/$userId"),
        headers: await _buildHeaders(),
      );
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
    return _getListWithCache(
      "$baseUrl/parent/$parentId/children",
      "parent_children_$parentId",
      (e) => UserModel.fromJson(e),
    );
  }

  Future<Map<String, dynamic>?> getChildSummaryForParent(int parentId, int studentId) async {
    return _getWithCache(
      "$baseUrl/parent/$parentId/child/$studentId/summary",
      "child_summary_${parentId}_$studentId",
      null,
    );
  }
}

