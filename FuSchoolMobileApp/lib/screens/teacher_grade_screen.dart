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
  int? _selectedClass;
  int? _selectedSemester;
  int? _selectedSubject;
  bool _loading = false;
  bool _loadingPage = true;

  @override
  void initState() {
    super.initState();
    _initData();
  }

  Future<void> _initData() async {
    final results = await Future.wait([
      _api.getClasses(),
      _api.getSemesters(),
      _api.getSubjects(),
    ]);
    setState(() {
      _classes = results[0];
      _semesters = results[1];
      _subjects = results[2];
      _loadingPage = false;
    });
  }

  Future<void> _loadStudentGrades() async {
    if (_selectedClass == null || _selectedSubject == null || _selectedSemester == null) return;
    setState(() => _loading = true);
    final data = await _api.getClassGrades(_selectedClass!, _selectedSubject!, _selectedSemester!);
    setState(() { _students = data; _loading = false; });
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
                      Expanded(child: _dropdown('Lớp học', _classes, _selectedClass, 'classId', 'className', (v) => setState(() { _selectedClass = v; _students = []; }))),
                      const SizedBox(width: 8),
                      Expanded(child: _dropdown('Học kỳ', _semesters, _selectedSemester, 'semesterId', 'semesterName', (v) => setState(() { _selectedSemester = v; _students = []; }))),
                    ]),
                    const SizedBox(height: 8),
                    Row(children: [
                      Expanded(child: _dropdown('Môn học', _subjects, _selectedSubject, 'subjectId', 'subjectName', (v) => setState(() { _selectedSubject = v; _students = []; }))),
                      const SizedBox(width: 8),
                      ElevatedButton(
                        onPressed: _loadStudentGrades,
                        style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF1565C0), foregroundColor: Colors.white, padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14)),
                        child: const Text('Xem'),
                      ),
                    ]),
                  ]),
                ),
                // Students
                Expanded(
                  child: _loading
                      ? const Center(child: CircularProgressIndicator())
                      : _students.isEmpty
                          ? const Center(child: Text('Chọn lớp, học kỳ và môn học để xem điểm'))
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

  Widget _dropdown(String hint, List items, int? value, String idKey, String labelKey, Function(int?) onChanged) {
    return DropdownButtonFormField<int>(
      value: value,
      decoration: InputDecoration(labelText: hint, isDense: true, border: const OutlineInputBorder(), contentPadding: const EdgeInsets.symmetric(horizontal: 10, vertical: 10)),
      items: items.map<DropdownMenuItem<int>>((item) => DropdownMenuItem(
        value: item[idKey] as int,
        child: Text(item[labelKey]?.toString() ?? '', overflow: TextOverflow.ellipsis),
      )).toList(),
      onChanged: (v) => onChanged(v),
    );
  }

  Widget _buildStudentGradeRow(Map<String, dynamic> student) {
    final gradeData = student['grade'];
    final currentScore = gradeData?['averageScore']?.toString() ?? '';
    final gradeId = gradeData?['gradeId'];
    final controller = TextEditingController(text: currentScore);

    return Container(
      margin: const EdgeInsets.only(bottom: 8),
      padding: const EdgeInsets.symmetric(horizontal: 12, vertical: 10),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(10),
        boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.04), blurRadius: 4)],
      ),
      child: Row(
        children: [
          Expanded(child: Text(student['fullName'] ?? '?', style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13))),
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
            onPressed: () => _saveGrade(student, gradeId, controller.text),
            child: const Text('Lưu', style: TextStyle(fontSize: 12)),
          ),
        ],
      ),
    );
  }

  Future<void> _saveGrade(Map<String, dynamic> student, int? gradeId, String scoreText) async {
    final score = double.tryParse(scoreText);
    if (score != null && (score < 0 || score > 10)) {
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Điểm phải từ 0 đến 10'), backgroundColor: Colors.red));
      return;
    }

    bool ok;
    if (gradeId != null && gradeId > 0) {
      ok = await _api.updateGrade(gradeId, score);
    } else {
      ok = await _api.createGrade(student['userId'], _selectedSubject!, _selectedSemester!, score);
    }

    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(
        content: Text(ok ? 'Lưu điểm thành công!' : 'Lỗi khi lưu điểm'),
        backgroundColor: ok ? Colors.green : Colors.red,
      ));
      if (ok) _loadStudentGrades();
    }
  }
}
