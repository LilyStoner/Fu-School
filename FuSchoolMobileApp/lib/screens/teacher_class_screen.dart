import 'package:flutter/material.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class TeacherClassScreen extends StatefulWidget {
  final UserModel user;
  const TeacherClassScreen({super.key, required this.user});

  @override
  State<TeacherClassScreen> createState() => _TeacherClassScreenState();
}

class _TeacherClassScreenState extends State<TeacherClassScreen> {
  final ApiService _api = ApiService();
  List<dynamic> _classes = [];
  List<dynamic> _students = [];
  Map<String, dynamic>? _selectedClass;
  bool _loading = true;
  bool _loadingStudents = false;

  @override
  void initState() {
    super.initState();
    _loadClasses();
  }

  Future<void> _loadClasses() async {
    setState(() => _loading = true);
    final data = await _api.getClasses();
    setState(() {
      _classes = data;
      _loading = false;
      // Auto-select homeroom class if teacher is homeroom teacher
      if (_classes.isNotEmpty) _selectClass(_classes[0]);
    });
  }

  Future<void> _selectClass(Map<String, dynamic> cls) async {
    setState(() { _selectedClass = cls; _loadingStudents = true; _students = []; });
    final data = await _api.getClassStudents(cls['classId']);
    setState(() { _students = data; _loadingStudents = false; });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Quản lý lớp', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF004D40),
        foregroundColor: Colors.white,
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : Row(
              children: [
                // Class list sidebar
                Container(
                  width: 110,
                  color: const Color(0xFF004D40),
                  child: ListView.builder(
                    itemCount: _classes.length,
                    itemBuilder: (_, i) {
                      final cls = _classes[i];
                      final selected = _selectedClass?['classId'] == cls['classId'];
                      return GestureDetector(
                        onTap: () => _selectClass(cls),
                        child: Container(
                          margin: const EdgeInsets.all(6),
                          padding: const EdgeInsets.all(10),
                          decoration: BoxDecoration(
                            color: selected ? Colors.white : Colors.white.withOpacity(0.1),
                            borderRadius: BorderRadius.circular(10),
                          ),
                          child: Column(children: [
                            Icon(Icons.class_, color: selected ? const Color(0xFF004D40) : Colors.white, size: 22),
                            const SizedBox(height: 4),
                            Text(cls['className'] ?? '', textAlign: TextAlign.center,
                                style: TextStyle(color: selected ? const Color(0xFF004D40) : Colors.white, fontWeight: FontWeight.bold, fontSize: 12)),
                            Text('Lớp ${cls['gradeLevel']}', style: TextStyle(color: selected ? Colors.grey : Colors.white54, fontSize: 10)),
                          ]),
                        ),
                      );
                    },
                  ),
                ),
                // Student list
                Expanded(
                  child: _loadingStudents
                      ? const Center(child: CircularProgressIndicator())
                      : Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            // Class header
                            if (_selectedClass != null)
                              Container(
                                width: double.infinity,
                                padding: const EdgeInsets.all(14),
                                color: Colors.white,
                                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                                  Text(_selectedClass!['className'] ?? '', style: const TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                                  Text('${_students.length} học sinh  ·  GVCN: ${_selectedClass!['homeRoomTeacherName'] ?? '---'}',
                                      style: const TextStyle(color: Colors.grey, fontSize: 12)),
                                ]),
                              ),
                            Expanded(
                              child: _students.isEmpty
                                  ? const Center(child: Text('Không có học sinh'))
                                  : ListView.builder(
                                      padding: const EdgeInsets.all(10),
                                      itemCount: _students.length,
                                      itemBuilder: (_, i) => _buildStudentCard(_students[i], i + 1),
                                    ),
                            ),
                          ],
                        ),
                ),
              ],
            ),
    );
  }

  Widget _buildStudentCard(Map<String, dynamic> student, int index) {
    final name = student['fullName'] ?? 'Không rõ';
    final initials = name.trim().isNotEmpty ? name.trim().split(' ').last[0].toUpperCase() : '?';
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
          CircleAvatar(
            radius: 18,
            backgroundColor: const Color(0xFF004D40).withOpacity(0.12),
            child: Text(initials, style: const TextStyle(color: Color(0xFF004D40), fontWeight: FontWeight.bold, fontSize: 14)),
          ),
          const SizedBox(width: 10),
          Expanded(
            child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
              Text(name, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13)),
              if (student['phone'] != null)
                Text(student['phone'], style: const TextStyle(color: Colors.grey, fontSize: 11)),
              if (student['email'] != null)
                Text(student['email'], style: const TextStyle(color: Colors.grey, fontSize: 11)),
            ]),
          ),
          Text('$index', style: const TextStyle(color: Colors.grey, fontSize: 12)),
        ],
      ),
    );
  }
}
