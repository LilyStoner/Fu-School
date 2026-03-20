import 'package:flutter/material.dart';
import '../models/notification_model.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class NotificationScreen extends StatefulWidget {
  final UserModel user;
  const NotificationScreen({super.key, required this.user});

  @override
  State<NotificationScreen> createState() => _NotificationScreenState();
}

class _NotificationScreenState extends State<NotificationScreen> {
  final ApiService _api = ApiService();
  List<NotificationModel> _notifications = [];
  List<dynamic> _classes = [];
  List<dynamic> _classStudents = [];
  List<UserModel> _recipientUsers = [];
  bool _loading = true;
  bool _unreadOnly = false;

  final TextEditingController _titleController = TextEditingController();
  final TextEditingController _contentController = TextEditingController();

  String _selectedType = 'Info';
  String _selectedScope = 'Class';
  String _userRoleFilter = 'All';
  int? _selectedClassId;
  int? _selectedUserId;
  int? _selectedStudentId;
  bool _includeParents = true;
  bool _sending = false;

  bool get _canSendNotification => widget.user.isTeacher || widget.user.isAdmin;

  @override
  void initState() {
    super.initState();
    _loadNotifications();
    if (_canSendNotification) {
      _loadClasses();
      _loadRecipientUsers();
    }
  }

  @override
  void dispose() {
    _titleController.dispose();
    _contentController.dispose();
    super.dispose();
  }

  Future<void> _loadNotifications() async {
    setState(() => _loading = true);
    final list = await _api.getNotifications(widget.user.userId, unreadOnly: _unreadOnly);
    setState(() {
      _notifications = list;
      _loading = false;
    });
  }

  Future<void> _loadClasses() async {
    final classes = await _api.getClasses();
    if (!mounted) return;
    setState(() {
      _classes = classes;
      if (_classes.isNotEmpty && _selectedClassId == null) {
        _selectedClassId = _parseInt(_classes.first['classId']);
      }
    });
    await _loadClassStudents();
  }

  Future<void> _loadClassStudents() async {
    if (_selectedClassId == null) {
      if (!mounted) return;
      setState(() {
        _classStudents = [];
        _selectedStudentId = null;
      });
      return;
    }

    final students = await _api.getClassStudents(_selectedClassId!);
    if (!mounted) return;
    setState(() {
      _classStudents = students;
      final containsSelected = _classStudents.any((s) => _parseInt(s['userId']) == _selectedStudentId);
      if (!containsSelected) {
        _selectedStudentId = _classStudents.isNotEmpty ? _parseInt(_classStudents.first['userId']) : null;
      }
    });
  }

  Future<void> _loadRecipientUsers() async {
    final role = _userRoleFilter == 'All' ? null : _userRoleFilter;
    final users = await _api.getUsers(role: role);
    if (!mounted) return;
    setState(() {
      _recipientUsers = users;
      final exists = _recipientUsers.any((u) => u.userId == _selectedUserId);
      if (!exists) {
        _selectedUserId = _recipientUsers.isNotEmpty ? _recipientUsers.first.userId : null;
      }
    });
  }

  Future<void> _onScopeChanged(String scope) async {
    setState(() {
      _selectedScope = scope;
    });

    if (scope == 'StudentAndRelated' && _classStudents.isEmpty) {
      await _loadClassStudents();
    }

    if (scope == 'User' && _recipientUsers.isEmpty) {
      await _loadRecipientUsers();
    }
  }

  Future<void> _markAllRead() async {
    await _api.markAllNotificationsRead(widget.user.userId);
    _loadNotifications();
  }

  Future<void> _sendNotification() async {
    final title = _titleController.text.trim();
    if (title.isEmpty) {
      _showSnack('Vui lòng nhập tiêu đề thông báo');
      return;
    }

    final payload = <String, dynamic>{
      'title': title,
      'content': _contentController.text.trim().isEmpty ? null : _contentController.text.trim(),
      'type': _selectedType,
      'targetScope': _selectedScope,
    };

    if (_selectedScope == 'User') {
      if (_selectedUserId == null) {
        _showSnack('Vui lòng chọn người nhận');
        return;
      }
      payload['userId'] = _selectedUserId;
    }

    if (_selectedScope == 'Class') {
      if (_selectedClassId == null) {
        _showSnack('Vui lòng chọn lớp');
        return;
      }
      payload['classId'] = _selectedClassId;
      payload['includeParents'] = _includeParents;
    }

    if (_selectedScope == 'StudentAndRelated') {
      if (_selectedStudentId == null) {
        _showSnack('Vui lòng chọn học sinh');
        return;
      }
      payload['studentId'] = _selectedStudentId;
    }

    setState(() => _sending = true);
    final result = await _api.sendNotification(payload);
    if (!mounted) return;
    setState(() => _sending = false);

    if (result['success'] == true) {
      final createdCount = result['createdCount'] ?? 0;
      _showSnack('Đã gửi thông báo cho $createdCount người nhận');
      _titleController.clear();
      _contentController.clear();
      _loadNotifications();
    } else {
      _showSnack(result['message'] ?? 'Gửi thông báo thất bại');
    }
  }

  int? _parseInt(dynamic value) {
    if (value == null) return null;
    if (value is int) return value;
    return int.tryParse(value.toString());
  }

  void _showSnack(String message) {
    ScaffoldMessenger.of(context).showSnackBar(SnackBar(content: Text(message)));
  }

  Color _typeColor(String? type) {
    switch (type) {
      case 'Warning': return Colors.orange;
      case 'Grade': return Colors.green;
      case 'Assignment': return Colors.purple;
      case 'Exam': return Colors.red;
      default: return Colors.blue;
    }
  }

  IconData _typeIcon(String? type) {
    switch (type) {
      case 'Warning': return Icons.warning_amber_rounded;
      case 'Grade': return Icons.school;
      case 'Assignment': return Icons.assignment;
      case 'Exam': return Icons.quiz;
      default: return Icons.notifications;
    }
  }

  @override
  Widget build(BuildContext context) {
    final unread = _notifications.where((n) => !n.isRead).length;
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            const Text('Thông báo', style: TextStyle(fontWeight: FontWeight.bold)),
            if (unread > 0)
              Text('$unread chưa đọc', style: const TextStyle(fontSize: 12)),
          ],
        ),
        backgroundColor: const Color(0xFF1565C0),
        foregroundColor: Colors.white,
        actions: [
          IconButton(
            onPressed: _loadNotifications,
            icon: const Icon(Icons.refresh),
          ),
          if (unread > 0)
            TextButton(
              onPressed: _markAllRead,
              child: const Text('Đọc tất cả', style: TextStyle(color: Colors.white70, fontSize: 13)),
            ),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: _loadNotifications,
        child: ListView(
          padding: const EdgeInsets.all(12),
          children: [
            if (_canSendNotification) _buildSendCard(),
            _buildFilterBar(),
            const SizedBox(height: 8),
            if (_loading)
              const Padding(
                padding: EdgeInsets.only(top: 50),
                child: Center(child: CircularProgressIndicator()),
              )
            else if (_notifications.isEmpty)
              const Padding(
                padding: EdgeInsets.only(top: 60),
                child: Column(
                  children: [
                    Icon(Icons.notifications_off, size: 64, color: Colors.grey),
                    SizedBox(height: 12),
                    Text('Không có thông báo', style: TextStyle(color: Colors.grey, fontSize: 16)),
                  ],
                ),
              )
            else
              ..._notifications.map(_buildNotificationTile),
          ],
        ),
      ),
    );
  }

  Widget _buildFilterBar() {
    return Container(
      padding: const EdgeInsets.all(12),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(12),
      ),
      child: Row(
        children: [
          const Text('Bộ lọc:', style: TextStyle(fontWeight: FontWeight.w600)),
          const SizedBox(width: 8),
          ChoiceChip(
            label: const Text('Tất cả'),
            selected: !_unreadOnly,
            onSelected: (v) {
              if (v) {
                setState(() => _unreadOnly = false);
                _loadNotifications();
              }
            },
          ),
          const SizedBox(width: 8),
          ChoiceChip(
            label: const Text('Chưa đọc'),
            selected: _unreadOnly,
            onSelected: (v) {
              if (v) {
                setState(() => _unreadOnly = true);
                _loadNotifications();
              }
            },
          ),
        ],
      ),
    );
  }

  Widget _buildSendCard() {
    return Container(
      margin: const EdgeInsets.only(bottom: 12),
      padding: const EdgeInsets.all(14),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(14),
        border: Border.all(color: const Color(0xFF1565C0).withValues(alpha: 0.15)),
      ),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          const Text(
            'Gửi thông báo',
            style: TextStyle(fontSize: 16, fontWeight: FontWeight.bold),
          ),
          const SizedBox(height: 10),
          TextField(
            controller: _titleController,
            decoration: const InputDecoration(
              labelText: 'Tiêu đề',
              border: OutlineInputBorder(),
              isDense: true,
            ),
          ),
          const SizedBox(height: 10),
          TextField(
            controller: _contentController,
            maxLines: 2,
            decoration: const InputDecoration(
              labelText: 'Nội dung',
              border: OutlineInputBorder(),
              isDense: true,
            ),
          ),
          const SizedBox(height: 10),
          Row(
            children: [
              Expanded(
                child: DropdownButtonFormField<String>(
                  initialValue: _selectedType,
                  decoration: const InputDecoration(
                    labelText: 'Loại',
                    border: OutlineInputBorder(),
                    isDense: true,
                  ),
                  items: const [
                    DropdownMenuItem(value: 'Info', child: Text('Info')),
                    DropdownMenuItem(value: 'Warning', child: Text('Warning')),
                    DropdownMenuItem(value: 'Assignment', child: Text('Assignment')),
                    DropdownMenuItem(value: 'Exam', child: Text('Exam')),
                    DropdownMenuItem(value: 'Grade', child: Text('Grade')),
                  ],
                  onChanged: (v) {
                    if (v != null) setState(() => _selectedType = v);
                  },
                ),
              ),
              const SizedBox(width: 10),
              Expanded(
                child: DropdownButtonFormField<String>(
                  initialValue: _selectedScope,
                  decoration: const InputDecoration(
                    labelText: 'Đối tượng',
                    border: OutlineInputBorder(),
                    isDense: true,
                  ),
                  items: const [
                    DropdownMenuItem(value: 'Class', child: Text('Theo lớp')),
                    DropdownMenuItem(value: 'User', child: Text('1 người dùng')),
                    DropdownMenuItem(value: 'StudentAndRelated', child: Text('HS + liên quan')),
                    DropdownMenuItem(value: 'Broadcast', child: Text('Toàn trường')),
                  ],
                  onChanged: (v) {
                    if (v != null) {
                      _onScopeChanged(v);
                    }
                  },
                ),
              ),
            ],
          ),
          const SizedBox(height: 10),
          if (_selectedScope == 'Class') ...[
            _buildClassSelector(),
            SwitchListTile(
              dense: true,
              contentPadding: EdgeInsets.zero,
              title: const Text('Gửi kèm cho phụ huynh', style: TextStyle(fontSize: 13)),
              value: _includeParents,
              onChanged: (v) => setState(() => _includeParents = v),
            ),
          ],
          if (_selectedScope == 'User') ...[
            DropdownButtonFormField<String>(
              key: ValueKey('role-filter-$_userRoleFilter'),
              initialValue: _userRoleFilter,
              decoration: const InputDecoration(
                labelText: 'Lọc theo vai trò',
                border: OutlineInputBorder(),
                isDense: true,
              ),
              items: const [
                DropdownMenuItem(value: 'All', child: Text('Tất cả')),
                DropdownMenuItem(value: 'Student', child: Text('Học sinh')),
                DropdownMenuItem(value: 'Parent', child: Text('Phụ huynh')),
                DropdownMenuItem(value: 'Teacher', child: Text('Giáo viên')),
                DropdownMenuItem(value: 'Admin', child: Text('Quản trị viên')),
              ],
              onChanged: (v) async {
                if (v == null) return;
                setState(() => _userRoleFilter = v);
                await _loadRecipientUsers();
              },
            ),
            const SizedBox(height: 8),
            DropdownButtonFormField<int>(
              key: ValueKey('user-select-${_selectedUserId ?? -1}-${_recipientUsers.length}'),
              initialValue: _selectedUserId,
              decoration: const InputDecoration(
                labelText: 'Chọn người nhận',
                border: OutlineInputBorder(),
                isDense: true,
              ),
              items: _recipientUsers
                  .map(
                    (u) => DropdownMenuItem<int>(
                      value: u.userId,
                      child: Text('${u.fullName ?? 'User #${u.userId}'} (${u.phone})'),
                    ),
                  )
                  .toList(),
              onChanged: (v) => setState(() => _selectedUserId = v),
            ),
          ],
          if (_selectedScope == 'StudentAndRelated') ...[
            _buildClassSelector(),
            const SizedBox(height: 8),
            DropdownButtonFormField<int>(
              key: ValueKey('student-select-${_selectedStudentId ?? -1}-${_classStudents.length}'),
              initialValue: _selectedStudentId,
              decoration: const InputDecoration(
                labelText: 'Chọn học sinh',
                border: OutlineInputBorder(),
                isDense: true,
              ),
              items: _classStudents
                  .map(
                    (s) => DropdownMenuItem<int>(
                      value: _parseInt(s['userId']),
                      child: Text(s['fullName']?.toString() ?? 'Học sinh'),
                    ),
                  )
                  .toList(),
              onChanged: (v) => setState(() => _selectedStudentId = v),
            ),
          ],
          const SizedBox(height: 10),
          SizedBox(
            width: double.infinity,
            child: ElevatedButton.icon(
              onPressed: _sending ? null : _sendNotification,
              icon: _sending
                  ? const SizedBox(
                      width: 16,
                      height: 16,
                      child: CircularProgressIndicator(strokeWidth: 2, color: Colors.white),
                    )
                  : const Icon(Icons.send),
              label: Text(_sending ? 'Đang gửi...' : 'Gửi thông báo'),
              style: ElevatedButton.styleFrom(
                backgroundColor: const Color(0xFF1565C0),
                foregroundColor: Colors.white,
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildClassSelector() {
    return DropdownButtonFormField<int>(
      key: ValueKey('class-select-${_selectedClassId ?? -1}-${_classes.length}'),
      initialValue: _selectedClassId,
      decoration: const InputDecoration(
        labelText: 'Chọn lớp',
        border: OutlineInputBorder(),
        isDense: true,
      ),
      items: _classes
          .map(
            (c) => DropdownMenuItem<int>(
              value: _parseInt(c['classId']),
              child: Text(c['className']?.toString() ?? 'Lớp'),
            ),
          )
          .toList(),
      onChanged: (v) async {
        setState(() {
          _selectedClassId = v;
          _selectedStudentId = null;
        });
        await _loadClassStudents();
      },
    );
  }

  Widget _buildNotificationTile(NotificationModel n) {
    return GestureDetector(
      onTap: () async {
        if (!n.isRead) {
          await _api.markNotificationRead(n.notificationId);
          _loadNotifications();
        }
        if (!mounted) return;
        showDialog(
          context: context,
          builder: (_) => AlertDialog(
            title: Text(n.title),
            content: Text(n.content ?? ''),
            actions: [TextButton(onPressed: () => Navigator.pop(context), child: const Text('Đóng'))],
          ),
        );
      },
      child: Container(
        margin: const EdgeInsets.only(bottom: 10),
        decoration: BoxDecoration(
          color: n.isRead ? Colors.white : const Color(0xFFE8F0FE),
          borderRadius: BorderRadius.circular(12),
          border: Border.all(
            color: n.isRead ? Colors.transparent : const Color(0xFF1565C0).withValues(alpha: 0.3),
          ),
          boxShadow: [
            BoxShadow(color: Colors.black.withValues(alpha: 0.05), blurRadius: 4, offset: const Offset(0, 2)),
          ],
        ),
        child: ListTile(
          leading: CircleAvatar(
            backgroundColor: _typeColor(n.type).withValues(alpha: 0.15),
            child: Icon(_typeIcon(n.type), color: _typeColor(n.type), size: 20),
          ),
          title: Text(
            n.title,
            style: TextStyle(
              fontWeight: n.isRead ? FontWeight.normal : FontWeight.bold,
              fontSize: 14,
            ),
          ),
          subtitle: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              if (n.content != null)
                Text(n.content!, maxLines: 1, overflow: TextOverflow.ellipsis, style: const TextStyle(fontSize: 12, color: Colors.grey)),
              Text(
                _formatDate(n.createdAt),
                style: const TextStyle(fontSize: 11, color: Colors.grey),
              ),
            ],
          ),
          trailing: n.isRead
              ? null
              : Container(
                  width: 8,
                  height: 8,
                  decoration: const BoxDecoration(color: Color(0xFF1565C0), shape: BoxShape.circle),
                ),
        ),
      ),
    );
  }

  String _formatDate(DateTime dt) {
    final now = DateTime.now();
    final diff = now.difference(dt);
    if (diff.inDays == 0) return 'Hôm nay ${dt.hour}:${dt.minute.toString().padLeft(2, '0')}';
    if (diff.inDays == 1) return 'Hôm qua';
    return '${dt.day}/${dt.month}/${dt.year}';
  }
}
