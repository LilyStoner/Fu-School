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
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _loadNotifications();
  }

  Future<void> _loadNotifications() async {
    setState(() => _loading = true);
    final list = await _api.getNotifications(widget.user.userId);
    setState(() {
      _notifications = list;
      _loading = false;
    });
  }

  Future<void> _markAllRead() async {
    await _api.markAllNotificationsRead(widget.user.userId);
    _loadNotifications();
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
          if (unread > 0)
            TextButton(
              onPressed: _markAllRead,
              child: const Text('Đọc tất cả', style: TextStyle(color: Colors.white70, fontSize: 13)),
            ),
        ],
      ),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _notifications.isEmpty
              ? const Center(
                  child: Column(
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: [
                      Icon(Icons.notifications_off, size: 64, color: Colors.grey),
                      SizedBox(height: 12),
                      Text('Không có thông báo', style: TextStyle(color: Colors.grey, fontSize: 16)),
                    ],
                  ),
                )
              : RefreshIndicator(
                  onRefresh: _loadNotifications,
                  child: ListView.builder(
                    padding: const EdgeInsets.all(12),
                    itemCount: _notifications.length,
                    itemBuilder: (ctx, i) {
                      final n = _notifications[i];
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
                              color: n.isRead ? Colors.transparent : const Color(0xFF1565C0).withOpacity(0.3),
                            ),
                            boxShadow: [
                              BoxShadow(color: Colors.black.withOpacity(0.05), blurRadius: 4, offset: const Offset(0, 2)),
                            ],
                          ),
                          child: ListTile(
                            leading: CircleAvatar(
                              backgroundColor: _typeColor(n.type).withOpacity(0.15),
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
                            trailing: n.isRead ? null : Container(
                              width: 8,
                              height: 8,
                              decoration: const BoxDecoration(color: Color(0xFF1565C0), shape: BoxShape.circle),
                            ),
                          ),
                        ),
                      );
                    },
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
