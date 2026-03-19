import 'package:flutter/material.dart';
import '../models/grade_model.dart';
import '../services/api_service.dart';

class GradeScreen extends StatefulWidget {
  final int userId;
  const GradeScreen({super.key, required this.userId});

  @override
  State<GradeScreen> createState() => _GradeScreenState();
}

class _GradeScreenState extends State<GradeScreen> {
  final ApiService _apiService = ApiService();
  late Future<List<GradeModel>> _gradesFuture;

  @override
  void initState() {
    super.initState();
    _gradesFuture = _apiService.getGrades(widget.userId);
  }

  // Hàm tính điểm trung bình tổng
  double _calculateGPA(List<GradeModel> grades) {
    final scoredGrades = grades.where((g) => g.averageScore != null).toList();
    if (scoredGrades.isEmpty) return 0.0;
    double sum = scoredGrades.fold(0, (prev, g) => prev + g.averageScore!);
    return sum / scoredGrades.length;
  }

  String _getRank(double gpa) {
    if (gpa >= 9.0) return "Xuất sắc";
    if (gpa >= 8.0) return "Giỏi";
    if (gpa >= 6.5) return "Khá";
    if (gpa >= 5.0) return "Trung bình";
    return "Yếu";
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Bảng điểm sinh viên', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: Colors.blue[800],
        foregroundColor: Colors.white,
        elevation: 0,
      ),
      body: FutureBuilder<List<GradeModel>>(
        future: _gradesFuture,
        builder: (context, snapshot) {
          if (snapshot.connectionState == ConnectionState.waiting) {
            return const Center(child: CircularProgressIndicator());
          } 
          
          if (snapshot.hasError) {
            return Center(child: Text("Lỗi: ${snapshot.error}"));
          }

          final grades = snapshot.data ?? [];
          if (grades.isEmpty) {
            return const Center(child: Text("Chưa có dữ liệu điểm"));
          }

          double gpa = _calculateGPA(grades);
          String rank = _getRank(gpa);

          // Nhóm điểm theo học kỳ
          Map<String, List<GradeModel>> groupedGrades = {};
          for (var grade in grades) {
            String semName = grade.semester.semesterName;
            groupedGrades.putIfAbsent(semName, () => []).add(grade);
          }

          return ListView(
            padding: const EdgeInsets.all(16),
            children: [
              // GPA Header Card
              _buildGPAHeader(gpa, rank, grades.length),
              const SizedBox(height: 20),
              
              const Text("Chi tiết các học kỳ", style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
              const SizedBox(height: 12),

              ...groupedGrades.entries.map((entry) {
                return _buildSemesterCard(entry.key, entry.value);
              }).toList(),
            ],
          );
        },
      ),
    );
  }

  Widget _buildGPAHeader(double gpa, String rank, int totalSubjects) {
    return Container(
      padding: const EdgeInsets.all(20),
      decoration: BoxDecoration(
        gradient: LinearGradient(colors: [Colors.blue[800]!, Colors.blue[400]!]),
        borderRadius: BorderRadius.circular(20),
        boxShadow: [BoxShadow(color: Colors.blue.withOpacity(0.3), blurRadius: 10, offset: const Offset(0, 5))],
      ),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceBetween,
        children: [
          Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              const Text("GPA Tổng kết", style: TextStyle(color: Colors.white70, fontSize: 14)),
              const SizedBox(height: 4),
              Text(gpa.toStringAsFixed(2), style: const TextStyle(color: Colors.white, fontSize: 32, fontWeight: FontWeight.bold)),
              const SizedBox(height: 4),
              Container(
                padding: const EdgeInsets.symmetric(horizontal: 8, vertical: 2),
                decoration: BoxDecoration(color: Colors.white24, borderRadius: BorderRadius.circular(12)),
                child: Text("Xếp loại: $rank", style: const TextStyle(color: Colors.white, fontSize: 12)),
              ),
            ],
          ),
          Column(
            children: [
              const Icon(Icons.auto_graph, color: Colors.white, size: 40),
              const SizedBox(height: 8),
              Text("$totalSubjects môn học", style: const TextStyle(color: Colors.white, fontSize: 12)),
            ],
          )
        ],
      ),
    );
  }

  Widget _buildSemesterCard(String semesterName, List<GradeModel> grades) {
    return Card(
      margin: const EdgeInsets.only(bottom: 16),
      elevation: 0,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(16), side: BorderSide(color: Colors.grey[200]!)),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Padding(
            padding: const EdgeInsets.all(16),
            child: Text(semesterName, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 16, color: Colors.blue)),
          ),
          const Divider(height: 1),
          ListView.separated(
            shrinkWrap: true,
            physics: const NeverScrollableScrollPhysics(),
            itemCount: grades.length,
            separatorBuilder: (_, __) => const Divider(height: 1),
            itemBuilder: (context, index) {
              final g = grades[index];
              return ListTile(
                title: Text(g.subject.subjectName, style: const TextStyle(fontSize: 14, fontWeight: FontWeight.w500)),
                subtitle: Text(g.subject.subjectCode, style: const TextStyle(fontSize: 12, color: Colors.grey)),
                trailing: Row(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    Text(
                      g.averageScore != null ? g.averageScore!.toStringAsFixed(1) : "-",
                      style: TextStyle(
                        fontSize: 16, 
                        fontWeight: FontWeight.bold, 
                        color: (g.averageScore ?? 0) >= 5.0 ? Colors.green[700] : Colors.red[700]
                      ),
                    ),
                    const SizedBox(width: 10),
                    Icon(
                      g.status == "Passed" ? Icons.check_circle : Icons.info_outline,
                      color: g.status == "Passed" ? Colors.green : Colors.orange,
                      size: 18,
                    )
                  ],
                ),
              );
            },
          ),
        ],
      ),
    );
  }
}
