import 'package:flutter/material.dart';

import '../models/user_model.dart';
import '../services/api_service.dart';

class TeacherClassGradeScreen extends StatefulWidget {
  final UserModel user;
  const TeacherClassGradeScreen({super.key, required this.user});

  @override
  State<TeacherClassGradeScreen> createState() => _TeacherClassGradeScreenState();
}

class _TeacherClassGradeScreenState extends State<TeacherClassGradeScreen> {
  final ApiService _api = ApiService();

  List<dynamic> _classes = [];
  List<dynamic> _semesters = [];
  List<dynamic> _subjects = [];
  List<dynamic> _students = [];

  int? _selectedClass;
  int? _selectedSemester;
  int? _selectedSubject;

  bool _loadingPage = true;
  bool _loadingGrades = false;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _initData();
  }

  Future<void> _initData() async {
    try {
      final results = await Future.wait([
        _api.getTeacherClassesForGrades(widget.user.userId),
        _api.getSemesters(),
      ]);

      final classes = results[0];
      final semesters = results[1];
      final firstClassId = classes.isNotEmpty
          ? _toInt(_pickValue(classes.first, ['classId', 'ClassId']))
          : null;

      final subjects = firstClassId != null
          ? await _api.getTeacherSubjectsForGrades(widget.user.userId, classId: firstClassId)
          : <dynamic>[];

      setState(() {
        _classes = classes;
        _semesters = semesters;
        _subjects = subjects;
        _selectedClass = firstClassId;
        _selectedSemester = _semesters.isNotEmpty
            ? _toInt(_pickValue(_semesters.first, ['semesterId', 'SemesterId']))
            : null;
        _selectedSubject = _subjects.isNotEmpty
            ? _toInt(_pickValue(_subjects.first, ['subjectId', 'SubjectId']))
            : null;
        _loadingPage = false;
      });

      if (_selectedClass != null && _selectedSemester != null && _selectedSubject != null) {
        await _loadGrades();
      }
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _loadingPage = false;
        _errorMessage = 'Không tải được dữ liệu xem điểm lớp';
      });
    }
  }

  Future<void> _onClassChanged(int? classId) async {
    setState(() {
      _selectedClass = classId;
      _students = [];
      _errorMessage = null;
    });

    if (classId == null) {
      setState(() {
        _subjects = [];
        _selectedSubject = null;
      });
      return;
    }

    final subjects = await _api.getTeacherSubjectsForGrades(widget.user.userId, classId: classId);
    if (!mounted) return;

    setState(() {
      _subjects = subjects;
      _selectedSubject = _subjects.isNotEmpty
          ? _toInt(_pickValue(_subjects.first, ['subjectId', 'SubjectId']))
          : null;
    });

    await _loadGrades();
  }

  Future<void> _loadGrades() async {
    if (_selectedClass == null || _selectedSubject == null || _selectedSemester == null) {
      return;
    }

    setState(() {
      _loadingGrades = true;
      _errorMessage = null;
    });

    final data = await _api.getClassGrades(_selectedClass!, _selectedSubject!, _selectedSemester!);

    if (!mounted) return;
    setState(() {
      _students = data;
      _loadingGrades = false;
      if (_students.isEmpty) {
        _errorMessage = 'Chưa có dữ liệu điểm cho bộ lọc đã chọn';
      }
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Điểm lớp', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF2E7D32),
        foregroundColor: Colors.white,
      ),
      body: _loadingPage
          ? const Center(child: CircularProgressIndicator())
          : Column(
              children: [
                Container(
                  color: Colors.white,
                  padding: const EdgeInsets.all(12),
                  child: Column(
                    children: [
                      Row(
                        children: [
                          Expanded(
                            child: _dropdown(
                              'Lớp học',
                              _classes,
                              _selectedClass,
                              ['classId', 'ClassId'],
                              ['className', 'ClassName'],
                              _onClassChanged,
                            ),
                          ),
                          const SizedBox(width: 8),
                          Expanded(
                            child: _dropdown(
                              'Học kỳ',
                              _semesters,
                              _selectedSemester,
                              ['semesterId', 'SemesterId'],
                              ['semesterName', 'SemesterName'],
                              (v) => setState(() {
                                _selectedSemester = v;
                                _students = [];
                                _errorMessage = null;
                              }),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 8),
                      Row(
                        children: [
                          Expanded(
                            child: _dropdown(
                              'Môn học',
                              _subjects,
                              _selectedSubject,
                              ['subjectId', 'SubjectId'],
                              ['subjectName', 'SubjectName'],
                              (v) => setState(() {
                                _selectedSubject = v;
                                _students = [];
                                _errorMessage = null;
                              }),
                            ),
                          ),
                          const SizedBox(width: 8),
                          ElevatedButton(
                            onPressed: _loadGrades,
                            style: ElevatedButton.styleFrom(
                              backgroundColor: const Color(0xFF2E7D32),
                              foregroundColor: Colors.white,
                              padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14),
                            ),
                            child: const Text('Xem'),
                          ),
                        ],
                      ),
                    ],
                  ),
                ),
                Expanded(
                  child: _loadingGrades
                      ? const Center(child: CircularProgressIndicator())
                      : _students.isEmpty
                          ? Center(child: Text(_errorMessage ?? 'Chọn lớp, học kỳ và môn để xem điểm'))
                          : RefreshIndicator(
                              onRefresh: _loadGrades,
                              child: ListView.builder(
                                padding: const EdgeInsets.all(12),
                                itemCount: _students.length,
                                itemBuilder: (_, i) => _buildStudentCard(_students[i]),
                              ),
                            ),
                ),
              ],
            ),
    );
  }

  Widget _buildStudentCard(Map<String, dynamic> student) {
    final fullName = _pickValue(student, ['fullName', 'FullName'])?.toString() ?? '?';
    final gradeData = _pickValue(student, ['grade', 'Grade']);
    final gradeMap = gradeData is Map ? Map<String, dynamic>.from(gradeData) : <String, dynamic>{};

    final scoreRaw = _pickValue(gradeMap, ['averageScore', 'AverageScore']);
    final score = scoreRaw is num ? scoreRaw.toDouble() : double.tryParse(scoreRaw?.toString() ?? '');
    final status = _pickValue(gradeMap, ['status', 'Status'])?.toString();

    final hasGrade = score != null;
    final scoreText = hasGrade ? score.toStringAsFixed(1) : '--';
    final scoreColor = !hasGrade
        ? Colors.grey
        : (score >= 5.0 ? const Color(0xFF2E7D32) : Colors.red.shade700);

    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(10),
        boxShadow: [
          BoxShadow(color: Colors.black.withValues(alpha: 0.04), blurRadius: 4),
        ],
      ),
      child: Row(
        children: [
          Expanded(
            child: Text(
              fullName,
              style: const TextStyle(fontWeight: FontWeight.w600, fontSize: 14),
            ),
          ),
          Container(
            width: 58,
            alignment: Alignment.center,
            child: Text(
              scoreText,
              style: TextStyle(
                fontWeight: FontWeight.bold,
                color: scoreColor,
                fontSize: 16,
              ),
            ),
          ),
          const SizedBox(width: 8),
          _buildStatusChip(status, hasGrade),
        ],
      ),
    );
  }

  Widget _buildStatusChip(String? status, bool hasGrade) {
    if (!hasGrade) {
      return const Chip(
        label: Text('Chưa nhập', style: TextStyle(fontSize: 11)),
        visualDensity: VisualDensity.compact,
      );
    }

    final passed = status == 'Passed';
    return Chip(
      label: Text(passed ? 'Đạt' : 'Chưa đạt', style: const TextStyle(fontSize: 11, color: Colors.white)),
      backgroundColor: passed ? const Color(0xFF2E7D32) : Colors.red.shade700,
      visualDensity: VisualDensity.compact,
    );
  }

  Widget _dropdown(
    String hint,
    List items,
    int? value,
    List<String> idKeys,
    List<String> labelKeys,
    Function(int?) onChanged,
  ) {
    final dropdownItems = items
        .map<DropdownMenuItem<int>?>((item) {
          final id = _toInt(_pickValue(item, idKeys));
          if (id == null) return null;
          final label = _pickValue(item, labelKeys)?.toString() ?? '';
          return DropdownMenuItem<int>(
            value: id,
            child: Text(label, overflow: TextOverflow.ellipsis),
          );
        })
        .whereType<DropdownMenuItem<int>>()
        .toList();

    final safeValue = dropdownItems.any((i) => i.value == value) ? value : null;

    return DropdownButtonFormField<int>(
      key: ValueKey('$hint-${dropdownItems.length}-${safeValue ?? -1}'),
      initialValue: safeValue,
      decoration: InputDecoration(
        labelText: hint,
        isDense: true,
        border: const OutlineInputBorder(),
        contentPadding: const EdgeInsets.symmetric(horizontal: 10, vertical: 10),
      ),
      items: dropdownItems,
      onChanged: (v) => onChanged(v),
    );
  }

  dynamic _pickValue(dynamic data, List<String> keys) {
    if (data is! Map) return null;
    for (final key in keys) {
      if (data.containsKey(key)) return data[key];
    }
    return null;
  }

  int? _toInt(dynamic value) {
    if (value == null) return null;
    if (value is int) return value;
    if (value is num) return value.toInt();
    return int.tryParse(value.toString());
  }
}
