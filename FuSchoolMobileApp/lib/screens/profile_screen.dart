import 'package:flutter/material.dart';
import '../models/user_model.dart';
import '../services/api_service.dart';

class ProfileScreen extends StatelessWidget {
  final UserModel user;
  const ProfileScreen({super.key, required this.user});

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        title: const Text('Hồ sơ cá nhân', style: TextStyle(fontWeight: FontWeight.bold)),
        backgroundColor: const Color(0xFF1565C0),
        foregroundColor: Colors.white,
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.center,
          children: [
            const SizedBox(height: 16),
            // Avatar
            Hero(
              tag: 'avatar-${user.userId}',
              child: Container(
                decoration: BoxDecoration(
                  shape: BoxShape.circle,
                  gradient: const LinearGradient(colors: [Color(0xFF1565C0), Color(0xFF42A5F5)]),
                  boxShadow: [BoxShadow(color: Colors.blue.withOpacity(0.3), blurRadius: 20, spreadRadius: 2)],
                ),
                child: CircleAvatar(
                  radius: 55,
                  backgroundColor: Colors.transparent,
                  child: Text(
                    (user.fullName?.isNotEmpty == true) ? user.fullName![0].toUpperCase() : '?',
                    style: const TextStyle(fontSize: 40, fontWeight: FontWeight.bold, color: Colors.white),
                  ),
                ),
              ),
            ),
            const SizedBox(height: 16),
            Text(
              user.fullName ?? 'Không có tên',
              style: const TextStyle(fontSize: 22, fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 8),
            // Role chips
            Wrap(
              spacing: 8,
              children: user.roles.map((r) => Chip(
                avatar: Icon(_roleIcon(r), size: 14, color: Colors.white),
                label: Text(_roleLabel(r), style: const TextStyle(color: Colors.white, fontSize: 12)),
                backgroundColor: _roleColor(r),
                padding: const EdgeInsets.symmetric(horizontal: 4),
              )).toList(),
            ),
            const SizedBox(height: 24),
            // Info card
            Container(
              decoration: BoxDecoration(
                color: Colors.white,
                borderRadius: BorderRadius.circular(16),
                boxShadow: [BoxShadow(color: Colors.black.withOpacity(0.05), blurRadius: 8)],
              ),
              child: Column(
                children: [
                  _infoTile(Icons.phone, 'Số điện thoại', user.phone),
                  if (user.email != null) ...[
                    const Divider(height: 1, indent: 56),
                    _infoTile(Icons.email, 'Email', user.email!),
                  ],
                  const Divider(height: 1, indent: 56),
                  _infoTile(Icons.badge, 'Mã người dùng', '#${user.userId}'),
                  const Divider(height: 1, indent: 56),
                  _infoTile(Icons.work, 'Vai trò', user.roles.map(_roleLabel).join(', ')),
                ],
              ),
            ),
            const SizedBox(height: 32),
            // Logout button
            SizedBox(
              width: double.infinity,
              child: ElevatedButton.icon(
                onPressed: () async {
                  await ApiService().clearAuthToken();
                  Navigator.of(context).popUntil((route) => route.isFirst);
                },
                icon: const Icon(Icons.logout),
                label: const Text('Đăng xuất'),
                style: ElevatedButton.styleFrom(
                  backgroundColor: Colors.red.shade400,
                  foregroundColor: Colors.white,
                  padding: const EdgeInsets.symmetric(vertical: 14),
                  shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _infoTile(IconData icon, String label, String value) {
    return ListTile(
      leading: Icon(icon, color: const Color(0xFF1565C0)),
      title: Text(label, style: const TextStyle(color: Colors.grey, fontSize: 12)),
      subtitle: Text(value, style: const TextStyle(fontWeight: FontWeight.bold)),
    );
  }

  Color _roleColor(String role) {
    switch (role) {
      case 'Admin': return Colors.red;
      case 'Teacher': return Colors.orange;
      case 'Student': return const Color(0xFF1565C0);
      case 'Parent': return Colors.green;
      default: return Colors.grey;
    }
  }

  String _roleLabel(String role) {
    switch (role) {
      case 'Admin': return 'Quản trị viên';
      case 'Teacher': return 'Giáo viên';
      case 'Student': return 'Học sinh';
      case 'Parent': return 'Phụ huynh';
      default: return role;
    }
  }

  IconData _roleIcon(String role) {
    switch (role) {
      case 'Admin': return Icons.admin_panel_settings;
      case 'Teacher': return Icons.school;
      case 'Student': return Icons.person;
      case 'Parent': return Icons.family_restroom;
      default: return Icons.person;
    }
  }
}
