import 'package:flutter/material.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class TeacherGradeScreen extends StatefulWidget {
  final UserModel user;
  const TeacherGradeScreen({super.key, required this.user});

  @override
  State<TeacherGradeScreen> createState() => _TeacherGradeScreenState();
}

class _TeacherGradeScreenState extends State<TeacherGradeScreen> {
  final ApiService _api = ApiService();
  List<dynamic> _classes = [];
  List<dynamic> _semesters = [];
  List<dynamic> _subjects = [];
  List<dynamic> _students = [];
  final Map<int, TextEditingController> _scoreControllers = {};
  int? _selectedClass;
  int? _selectedSemester;
  int? _selectedSubject;
  bool _loading = false;
  bool _loadingPage = true;
  bool _savingAll = false;
  String? _errorMessage;

  @override
  void initState() {
    super.initState();
    _initData();
  }

  @override
  void dispose() {
    for (final c in _scoreControllers.values) {
      c.dispose();
    }
    super.dispose();
  }

  Future<void> _initData() async {
    try {
      final results = await Future.wait([
        _api.getTeacherClassesForGrades(widget.user.userId),
        _api.getSemesters(),
      ]);

      final classes = results[0];
      final semesters = results[1];
      final subjects = classes.isNotEmpty
          ? await _api.getTeacherSubjectsForGrades(
              widget.user.userId,
              classId: _toInt(_pickValue(classes.first, ['classId', 'ClassId'])),
            )
          : <dynamic>[];

      setState(() {
        _classes = classes;
        _semesters = semesters;
        _subjects = subjects;
        _selectedClass = _classes.isNotEmpty ? _toInt(_pickValue(_classes.first, ['classId', 'ClassId'])) : null;
        _selectedSemester = _semesters.isNotEmpty ? _toInt(_pickValue(_semesters.first, ['semesterId', 'SemesterId'])) : null;
        _selectedSubject = _subjects.isNotEmpty ? _toInt(_pickValue(_subjects.first, ['subjectId', 'SubjectId'])) : null;
        _loadingPage = false;
      });

      if (_selectedClass != null && _selectedSemester != null && _selectedSubject != null) {
        await _loadStudentGrades();
      }
    } catch (_) {
      if (!mounted) return;
      setState(() {
        _loadingPage = false;
        _errorMessage = 'Không tải được dữ liệu lớp, học kỳ hoặc môn học';
      });
    }
  }

  Future<void> _loadStudentGrades() async {
    if (_selectedClass == null || _selectedSubject == null || _selectedSemester == null) return;
    setState(() {
      _loading = true;
      _errorMessage = null;
    });
    final data = await _api.getClassGrades(_selectedClass!, _selectedSubject!, _selectedSemester!);
    if (!mounted) return;
    setState(() {
      _students = data;
      _loading = false;
      if (data.isEmpty) {
        _errorMessage = 'Không có dữ liệu điểm cho bộ lọc đã chọn';
      }
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Nhập điểm', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF1565C0),
        foregroundColor: Colors.white,
      ),
      body: _loadingPage
          ? const Center(child: CircularProgressIndicator())
          : Column(
              children: [
                // Filters
                Container(
                  color: Colors.white,
                  padding: const EdgeInsets.all(12),
                  child: Column(children: [
                    Row(children: [
                      Expanded(child: _dropdown('Lớp học', _classes, _selectedClass, ['classId', 'ClassId'], ['className', 'ClassName'], _onClassChanged)),
                      const SizedBox(width: 8),
                      Expanded(child: _dropdown('Học kỳ', _semesters, _selectedSemester, ['semesterId', 'SemesterId'], ['semesterName', 'SemesterName'], (v) => setState(() { _selectedSemester = v; _students = []; _errorMessage = null; }))),
                    ]),
                    const SizedBox(height: 8),
                    Row(children: [
                      Expanded(child: _dropdown('Môn học', _subjects, _selectedSubject, ['subjectId', 'SubjectId'], ['subjectName', 'SubjectName'], (v) => setState(() { _selectedSubject = v; _students = []; _errorMessage = null; }))),
                      const SizedBox(width: 8),
                      ElevatedButton(
                        onPressed: _loadStudentGrades,
                        style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF1565C0), foregroundColor: Colors.white, padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14)),
                        child: const Text('Xem'),
                      ),
                      const SizedBox(width: 8),
                      ElevatedButton(
                        onPressed: _students.isEmpty || _savingAll ? null : _saveAllGrades,
                        style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF2E7D32), foregroundColor: Colors.white, padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 14)),
                        child: _savingAll
                            ? const SizedBox(
                                width: 16,
                                height: 16,
                                child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                              )
                            : const Text('Lưu tất cả'),
                      ),
                    ]),
                  ]),
                ),
                // Students
                Expanded(
                  child: _loading
                      ? const Center(child: CircularProgressIndicator())
                    : _students.isEmpty
                      ? Center(child: Text(_errorMessage ?? 'Chọn lớp, học kỳ và môn học để xem điểm'))
                          : ListView.builder(
                              padding: const EdgeInsets.all(12),
                              itemCount: _students.length,
                              itemBuilder: (_, i) => _buildStudentGradeRow(_students[i]),
                            ),
                ),
              ],
            ),
    );
  }

  Widget _dropdown(String hint, List items, int? value, List<String> idKeys, List<String> labelKeys, Function(int?) onChanged) {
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
      decoration: InputDecoration(labelText: hint, isDense: true, border: const OutlineInputBorder(), contentPadding: const EdgeInsets.symmetric(horizontal: 10, vertical: 10)),
      items: dropdownItems,
      onChanged: (v) => onChanged(v),
    );
  }

  Widget _buildStudentGradeRow(Map<String, dynamic> student) {
    final userId = _toInt(_pickValue(student, ['userId', 'UserId']));
    final fullName = _pickValue(student, ['fullName', 'FullName'])?.toString() ?? '?';
    final gradeData = _pickValue(student, ['grade', 'Grade']);
    final gradeMap = gradeData is Map ? Map<String, dynamic>.from(gradeData) : <String, dynamic>{};
    final gradeId = _toInt(_pickValue(gradeMap, ['gradeId', 'GradeId']));
    final currentScore = _pickValue(gradeMap, ['averageScore', 'AverageScore'])?.toString() ?? '';

    if (userId == null) return const SizedBox.shrink();
    final controller = _scoreControllers.putIfAbsent(userId, () => TextEditingController(text: currentScore));
    if (controller.text != currentScore && !_loading) {
      controller.text = currentScore;
    }

    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(10),
        boxShadow: [BoxShadow(color: Colors.black.withValues(alpha: 0.04), blurRadius: 4)],
      ),
      child: Row(
        children: [
          Expanded(child: Text(fullName, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13))),
          SizedBox(
            width: 80,
            child: TextField(
              controller: controller,
              keyboardType: const TextInputType.numberWithOptions(decimal: true),
              decoration: const InputDecoration(hintText: '0-10', isDense: true, border: OutlineInputBorder(), contentPadding: EdgeInsets.symmetric(horizontal: 8, vertical: 8)),
              textAlign: TextAlign.center,
            ),
          ),
          const SizedBox(width: 8),
          ElevatedButton(
            style: ElevatedButton.styleFrom(padding: const EdgeInsets.symmetric(horizontal: 10, vertical: 8), backgroundColor: const Color(0xFF1565C0), foregroundColor: Colors.white),
            onPressed: () => _saveGrade(userId, gradeId, controller.text),
            child: const Text('Lưu', style: TextStyle(fontSize: 12)),
          ),
        ],
      ),
    );
  }

  Future<void> _saveGrade(int userId, int? gradeId, String scoreText) async {
    final normalized = scoreText.trim().replaceAll(',', '.');
    final score = normalized.isEmpty ? null : double.tryParse(normalized);
    if (normalized.isNotEmpty && score == null) {
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Điểm không hợp lệ'), backgroundColor: Colors.red));
      return;
    }

    if (score != null && (score < 0 || score > 10)) {
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Điểm phải từ 0 đến 10'), backgroundColor: Colors.red));
      return;
    }

    bool ok;
    if (gradeId != null && gradeId > 0) {
      ok = await _api.updateGrade(gradeId, score);
    } else {
      ok = await _api.createGrade(userId, _selectedSubject!, _selectedSemester!, score);
    }

    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(
        content: Text(ok ? 'Lưu điểm thành công!' : 'Lỗi khi lưu điểm'),
        backgroundColor: ok ? Colors.green : Colors.red,
      ));
      if (ok) _loadStudentGrades();
    }
  }

  Future<void> _saveAllGrades() async {
    if (_selectedClass == null || _selectedSubject == null || _selectedSemester == null) {
      _showSnack('Vui lòng chọn đầy đủ lớp, học kỳ, môn học', isError: true);
      return;
    }

    final items = <Map<String, dynamic>>[];
    for (final student in _students) {
      final userId = _toInt(_pickValue(student, ['userId', 'UserId']));
      if (userId == null) continue;

      final controller = _scoreControllers[userId];
      if (controller == null) continue;

      final normalized = controller.text.trim().replaceAll(',', '.');
      final score = normalized.isEmpty ? null : double.tryParse(normalized);
      if (normalized.isNotEmpty && score == null) {
        _showSnack('Có điểm không hợp lệ ở học sinh ID $userId', isError: true);
        return;
      }
      if (score != null && (score < 0 || score > 10)) {
        _showSnack('Điểm phải từ 0 đến 10 (userId $userId)', isError: true);
        return;
      }

      items.add({
        'userId': userId,
        'averageScore': score,
      });
    }

    if (items.isEmpty) {
      _showSnack('Không có dữ liệu để lưu', isError: true);
      return;
    }

    setState(() => _savingAll = true);
    final result = await _api.bulkUpsertGrades(
      classId: _selectedClass!,
      subjectId: _selectedSubject!,
      semesterId: _selectedSemester!,
      items: items,
    );
    if (!mounted) return;
    setState(() => _savingAll = false);

    if (result['success'] == true) {
      _showSnack('Lưu tất cả thành công (${result['total']} học sinh)');
      await _loadStudentGrades();
    } else {
      _showSnack(result['message']?.toString() ?? 'Lưu tất cả thất bại', isError: true);
    }
  }

  void _showSnack(String message, {bool isError = false}) {
    ScaffoldMessenger.of(context).showSnackBar(
      SnackBar(
        content: Text(message),
        backgroundColor: isError ? Colors.red : Colors.green,
      ),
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

  void _onClassChanged(int? classId) {
    setState(() {
      _selectedClass = classId;
      _students = [];
      _errorMessage = null;
    });
    _refreshSubjectsForClass();
  }

  Future<void> _refreshSubjectsForClass() async {
    final classId = _selectedClass;
    if (classId == null) return;
    final subjects = await _api.getTeacherSubjectsForGrades(widget.user.userId, classId: classId);
    if (!mounted) return;
    final selectedStillValid = subjects.any((s) => _toInt(_pickValue(s, ['subjectId', 'SubjectId'])) == _selectedSubject);
    super.setState(() {
      _subjects = subjects;
      if (!selectedStillValid) {
        _selectedSubject = subjects.isNotEmpty ? _toInt(_pickValue(subjects.first, ['subjectId', 'SubjectId'])) : null;
      }
    });
  }
}
