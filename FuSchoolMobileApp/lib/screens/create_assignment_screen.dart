import 'package:flutter/material.dart';
import '../models/user_model.dart';
import '../models/assignment_model.dart';
import '../services/api_service.dart';

class CreateAssignmentScreen extends StatefulWidget {
  final UserModel user;
  final AssignmentModel? editAssignment; // null = create, non-null = edit
  const CreateAssignmentScreen({super.key, required this.user, this.editAssignment});

  @override
  State<CreateAssignmentScreen> createState() => _CreateAssignmentScreenState();
}

class _CreateAssignmentScreenState extends State<CreateAssignmentScreen> {
  final ApiService _api = ApiService();
  final _formKey = GlobalKey<FormState>();
  final _titleController = TextEditingController();
  final _descController = TextEditingController();

  List<dynamic> _classes = [];
  List<dynamic> _subjects = [];
  int? _selectedClass;
  int? _selectedSubject;
  DateTime? _dueDate;
  bool _loading = true;
  bool _saving = false;

  @override
  void initState() {
    super.initState();
    _init();
    if (widget.editAssignment != null) {
      _titleController.text = widget.editAssignment!.title;
      _descController.text = widget.editAssignment!.description ?? '';
    }
  }

  Future<void> _init() async {
    final results = await Future.wait([_api.getClasses(), _api.getSubjects()]);
    setState(() { _classes = results[0]; _subjects = results[1]; _loading = false; });
  }

  @override
  void dispose() {
    _titleController.dispose();
    _descController.dispose();
    super.dispose();
  }

  Future<void> _pickDate() async {
    final picked = await showDatePicker(
      context: context,
      initialDate: _dueDate ?? DateTime.now().add(const Duration(days: 7)),
      firstDate: DateTime.now(),
      lastDate: DateTime.now().add(const Duration(days: 180)),
    );
    if (picked != null) setState(() => _dueDate = picked);
  }

  Future<void> _submit() async {
    if (!_formKey.currentState!.validate()) return;
    if (_selectedClass == null || _selectedSubject == null) {
      ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Vui lòng chọn lớp và môn học')));
      return;
    }
    setState(() => _saving = true);

    final ok = await _api.createAssignment(
      title: _titleController.text,
      description: _descController.text.isEmpty ? null : _descController.text,
      subjectId: _selectedSubject!,
      classId: _selectedClass!,
      teacherId: widget.user.userId,
      dueDate: _dueDate,
    );

    setState(() => _saving = false);
    if (mounted) {
      ScaffoldMessenger.of(context).showSnackBar(SnackBar(
        content: Text(ok ? 'Tạo bài tập thành công!' : 'Lỗi khi tạo bài tập'),
        backgroundColor: ok ? Colors.green : Colors.red,
      ));
      if (ok) Navigator.pop(context, true);
    }
  }

  @override
  Widget build(BuildContext context) {
    final isEdit = widget.editAssignment != null;
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: Text(isEdit ? 'Sửa bài tập' : 'Tạo bài tập mới', style: const TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF6A1B9A),
        foregroundColor: Colors.white,
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : SingleChildScrollView(
              padding: const EdgeInsets.all(16),
              child: Form(
                key: _formKey,
                child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                  // Title
                  _sectionLabel('Tiêu đề bài tập *'),
                  TextFormField(
                    controller: _titleController,
                    decoration: _inputDeco('Nhập tiêu đề bài tập...'),
                    validator: (v) => (v == null || v.isEmpty) ? 'Không được để trống' : null,
                    maxLines: 1,
                  ),
                  const SizedBox(height: 16),

                  // Description
                  _sectionLabel('Mô tả / Yêu cầu'),
                  TextFormField(
                    controller: _descController,
                    decoration: _inputDeco('Nhập mô tả, yêu cầu, hướng dẫn...'),
                    maxLines: 4,
                  ),
                  const SizedBox(height: 16),

                  // Class & Subject
                  Row(children: [
                    Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                      _sectionLabel('Lớp *'),
                      DropdownButtonFormField<int>(
                        value: _selectedClass,
                        decoration: _inputDeco('Chọn lớp'),
                        items: _classes.map<DropdownMenuItem<int>>((c) => DropdownMenuItem(value: c['classId'] as int, child: Text(c['className'] ?? ''))).toList(),
                        onChanged: (v) => setState(() => _selectedClass = v),
                      ),
                    ])),
                    const SizedBox(width: 12),
                    Expanded(child: Column(crossAxisAlignment: CrossAxisAlignment.start, children: [
                      _sectionLabel('Môn học *'),
                      DropdownButtonFormField<int>(
                        value: _selectedSubject,
                        decoration: _inputDeco('Chọn môn'),
                        items: _subjects.map<DropdownMenuItem<int>>((s) => DropdownMenuItem(value: s['subjectId'] as int, child: Text(s['subjectName'] ?? '', overflow: TextOverflow.ellipsis))).toList(),
                        onChanged: (v) => setState(() => _selectedSubject = v),
                      ),
                    ])),
                  ]),
                  const SizedBox(height: 16),

                  // Due date
                  _sectionLabel('Hạn nộp bài'),
                  GestureDetector(
                    onTap: _pickDate,
                    child: Container(
                      padding: const EdgeInsets.symmetric(horizontal: 14, vertical: 14),
                      decoration: BoxDecoration(color: Colors.white, borderRadius: BorderRadius.circular(8), border: Border.all(color: Colors.grey.shade300)),
                      child: Row(children: [
                        const Icon(Icons.calendar_today, color: Color(0xFF6A1B9A), size: 18),
                        const SizedBox(width: 8),
                        Text(
                          _dueDate == null ? 'Chọn ngày hạn nộp' : '${_dueDate!.day}/${_dueDate!.month}/${_dueDate!.year}',
                          style: TextStyle(color: _dueDate == null ? Colors.grey : Colors.black),
                        ),
                      ]),
                    ),
                  ),
                  const SizedBox(height: 32),

                  SizedBox(
                    width: double.infinity,
                    height: 50,
                    child: ElevatedButton.icon(
                      onPressed: _saving ? null : _submit,
                      icon: _saving ? const SizedBox(width: 20, height: 20, child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white)) : const Icon(Icons.send),
                      label: Text(_saving ? 'Đang lưu...' : isEdit ? 'Cập nhật' : 'Tạo bài tập'),
                      style: ElevatedButton.styleFrom(backgroundColor: const Color(0xFF6A1B9A), foregroundColor: Colors.white),
                    ),
                  ),
                ]),
              ),
            ),
    );
  }

  Widget _sectionLabel(String label) => Padding(
    padding: const EdgeInsets.only(bottom: 6),
    child: Text(label, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13)),
  );

  InputDecoration _inputDeco(String hint) => InputDecoration(
    hintText: hint, filled: true, fillColor: Colors.white,
    border: OutlineInputBorder(borderRadius: BorderRadius.circular(8), borderSide: BorderSide(color: Colors.grey.shade300)),
    enabledBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(8), borderSide: BorderSide(color: Colors.grey.shade300)),
  );
}
