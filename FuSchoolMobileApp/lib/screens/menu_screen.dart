import 'package:flutter/material.dart';
import '../models/user_model.dart';
import '../models/news_model.dart';
import '../services/api_service.dart';
import 'schedule_screen.dart';
import 'grade_screen.dart';
import 'notification_screen.dart';
import 'assignment_screen.dart';
import 'exam_schedule_screen.dart';
import 'profile_screen.dart';
import 'attendance_screen.dart';
import 'tuition_screen.dart';
import 'teacher_attendance_screen.dart';
import 'teacher_grade_screen.dart';
import 'teacher_class_grade_screen.dart';
import 'teacher_class_screen.dart';
import 'create_assignment_screen.dart';
import 'login.dart';

class MenuScreen extends StatefulWidget {
  final UserModel user;
  const MenuScreen({super.key, required this.user});

  @override
  State<MenuScreen> createState() => _MenuScreenState();
}

class _MenuScreenState extends State<MenuScreen> {
  final ApiService _api = ApiService();
  late Future<List<NewsModel>> _newsFuture;
  int _unreadCount = 0;

  // For Parent role
  List<UserModel> _children = [];
  UserModel? _selectedChild;
  bool _isLoadingChildren = false;

  @override
  void initState() {
    super.initState();
    _newsFuture = _api.getLatestNews(5);
    _loadUnreadCount();
    if (widget.user.isParent) {
      _loadChildren();
    }
  }

  Future<void> _loadChildren() async {
    setState(() => _isLoadingChildren = true);
    final children = await _api.getParentChildren(widget.user.userId);
    if (mounted) {
      setState(() {
        _children = children;
        if (_children.isNotEmpty) {
          _selectedChild = _children.first;
        }
        _isLoadingChildren = false;
      });
      if (_selectedChild != null) {
        _loadUnreadCountForChild(_selectedChild!.userId);
      }
    }
  }

  Future<void> _loadUnreadCountForChild(int childId) async {
    final count = await _api.getUnreadCount(childId);
    if (mounted) setState(() => _unreadCount = count);
  }

  Future<void> _loadUnreadCount() async {
    final count = await _api.getUnreadCount(widget.user.userId);
    if (mounted) setState(() => _unreadCount = count);
  }

  void _handleLogout() {
    showDialog(
      context: context,
      builder: (ctx) => AlertDialog(
        title: const Text('Đăng xuất'),
        content: const Text('Bạn có chắc chắn muốn thoát ứng dụng?'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(ctx), child: const Text('Hủy')),
          TextButton(
            onPressed: () async {
              Navigator.pop(ctx);
              await _api.clearAuthToken();
              Navigator.pushAndRemoveUntil(
                context,
                MaterialPageRoute(builder: (_) => const LoginScreen()),
                (route) => false,
              );
            },
            child: const Text('Đăng xuất', style: TextStyle(color: Colors.red)),
          ),
        ],
      ),
    );
  }

  List<_MenuItem> get _menuItems {
    final u = widget.user;
    final items = <_MenuItem>[];
    final isTeacherOnly = u.isTeacher && !u.isStudent;

    // Determine target user for data screens
    UserModel targetUser = (u.isParent && _selectedChild != null) ? _selectedChild! : u;

    items.add(_MenuItem(Icons.calendar_today, 'Thời khoá biểu', const Color(0xFF1565C0),
        screen: ScheduleScreen(userId: targetUser.userId, isTeacher: isTeacherOnly)));
    
    items.add(_MenuItem(
      Icons.school,
      isTeacherOnly ? 'Điểm lớp' : 'Điểm số',
      const Color(0xFF2E7D32),
      screen: isTeacherOnly ? TeacherClassGradeScreen(user: u) : GradeScreen(userId: targetUser.userId),
    ));

    if (u.isStudent || u.isParent) {
      items.add(_MenuItem(Icons.quiz, 'Lịch thi', const Color(0xFFC62828),
          screen: ExamScheduleScreen(user: targetUser)));
      items.add(_MenuItem(Icons.assignment, 'Bài tập', const Color(0xFF6A1B9A),
          screen: AssignmentScreen(user: targetUser)));
      items.add(_MenuItem(Icons.fact_check, 'Điểm danh', const Color(0xFF00695C),
          screen: AttendanceScreen(user: targetUser)));
      items.add(_MenuItem(Icons.payment, 'Học phí', const Color(0xFF1A237E),
          screen: TuitionScreen(user: targetUser)));
    }

    if (isTeacherOnly) {
      items.add(_MenuItem(Icons.fact_check, 'Điểm danh CV', const Color(0xFF00695C),
          screen: TeacherAttendanceScreen(user: u)));
      items.add(_MenuItem(Icons.grade, 'Nhập điểm', const Color(0xFF1565C0),
          screen: TeacherGradeScreen(user: u)));
      items.add(_MenuItem(Icons.people, 'Quản lý lớp', const Color(0xFF004D40),
          screen: TeacherClassScreen(user: u)));
      items.add(_MenuItem(Icons.add_box, 'Tạo bài tập', const Color(0xFF6A1B9A),
          screen: CreateAssignmentScreen(user: u)));
    }

    if (u.isAdmin) {
      items.add(_MenuItem(Icons.admin_panel_settings, 'Quản trị', const Color(0xFFB71C1C)));
      items.add(_MenuItem(Icons.bar_chart, 'Báo cáo', const Color(0xFF4A148C)));
    }

    items.add(_MenuItem(Icons.notifications, 'Thông báo', const Color(0xFFE65100),
        screen: NotificationScreen(user: targetUser), badge: _unreadCount));
    items.add(_MenuItem(Icons.person, 'Hồ sơ', const Color(0xFF37474F),
        screen: ProfileScreen(user: u)));

    return items;
  }

  @override
  Widget build(BuildContext context) {
    final u = widget.user;
    return Scaffold(
      backgroundColor: const Color(0xFFF0F4FF),
      appBar: AppBar(
        automaticallyImplyLeading: false,
        flexibleSpace: Container(
          decoration: const BoxDecoration(
            gradient: LinearGradient(
              colors: [Color(0xFF0D47A1), Color(0xFF1976D2)],
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
            ),
          ),
        ),
        title: Row(
          children: [
            GestureDetector(
              onTap: () => Navigator.push(context, MaterialPageRoute(builder: (_) => ProfileScreen(user: u))),
              child: Hero(
                tag: 'avatar-${u.userId}',
                child: CircleAvatar(
                  backgroundColor: Colors.white24,
                  child: Text(
                    (u.fullName?.isNotEmpty == true) ? u.fullName![0].toUpperCase() : '?',
                    style: const TextStyle(fontWeight: FontWeight.bold, color: Colors.white),
                  ),
                ),
              ),
            ),
            const SizedBox(width: 10),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text('Xin chào, ${u.fullName?.split(' ').last ?? ''}',
                      style: const TextStyle(fontSize: 16, fontWeight: FontWeight.bold, color: Colors.white)),
                  Text(u.displayRole,
                      style: const TextStyle(fontSize: 12, color: Colors.white70)),
                ],
              ),
            ),
          ],
        ),
        actions: [
          IconButton(
            icon: const Icon(Icons.logout, color: Colors.white),
            onPressed: _handleLogout,
            tooltip: 'Đăng xuất',
          ),
        ],
      ),
      body: RefreshIndicator(
        onRefresh: () async {
          await _loadUnreadCount();
          setState(() { _newsFuture = _api.getLatestNews(5); });
        },
        child: SingleChildScrollView(
          physics: const AlwaysScrollableScrollPhysics(),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Container(
                width: double.infinity,
                padding: const EdgeInsets.all(16),
                decoration: const BoxDecoration(
                  gradient: LinearGradient(colors: [Color(0xFF1976D2), Color(0xFF42A5F5)]),
                  borderRadius: BorderRadius.only(bottomLeft: Radius.circular(24), bottomRight: Radius.circular(24)),
                ),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    const Text('Trường THPT FU', style: TextStyle(color: Colors.white70, fontSize: 12)),
                    const SizedBox(height: 4),
                    Text(
                      _greeting(),
                      style: const TextStyle(color: Colors.white, fontSize: 18, fontWeight: FontWeight.bold),
                    ),
                    if (u.isParent) ...[
                      const SizedBox(height: 12),
                      const Text('Đang xem thông tin của con:', style: TextStyle(color: Colors.white70, fontSize: 12)),
                      const SizedBox(height: 4),
                      _isLoadingChildren 
                        ? const LinearProgressIndicator(backgroundColor: Colors.white24, color: Colors.white)
                        : Container(
                            padding: const EdgeInsets.symmetric(horizontal: 12),
                            decoration: BoxDecoration(
                              color: Colors.white24,
                              borderRadius: BorderRadius.circular(8),
                            ),
                            child: DropdownButton<UserModel>(
                              value: _selectedChild,
                              dropdownColor: Colors.blue[900],
                              icon: const Icon(Icons.arrow_drop_down, color: Colors.white),
                              underline: const SizedBox(),
                              isExpanded: true,
                              hint: const Text('Chọn học sinh', style: TextStyle(color: Colors.white70)),
                              items: _children.map((child) => DropdownMenuItem(
                                value: child,
                                child: Text(child.fullName ?? '', style: const TextStyle(color: Colors.white)),
                              )).toList(),
                              onChanged: (val) {
                                setState(() {
                                  _selectedChild = val;
                                  _loadUnreadCountForChild(val!.userId);
                                });
                              },
                            ),
                          ),
                    ],
                  ],
                ),
              ),

              Padding(
                padding: const EdgeInsets.all(16),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    const Text('Tiện ích', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
                    const SizedBox(height: 12),
                    GridView.builder(
                      shrinkWrap: true,
                      physics: const NeverScrollableScrollPhysics(),
                      itemCount: _menuItems.length,
                      gridDelegate: const SliverGridDelegateWithFixedCrossAxisCount(
                        crossAxisCount: 3, // Giảm xuống 3 cột để nhìn "kín" và đẹp hơn
                        crossAxisSpacing: 12,
                        mainAxisSpacing: 12,
                        childAspectRatio: 0.95, // Điều chỉnh tỷ lệ để ô cân đối
                      ),
                      itemBuilder: (context, index) => _buildMenuCell(context, _menuItems[index]),
                    ),
                  ],
                ),
              ),

              Padding(
                padding: const EdgeInsets.symmetric(horizontal: 16),
                child: const Text('Tin tức mới nhất', style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold)),
              ),
              const SizedBox(height: 10),
              FutureBuilder<List<NewsModel>>(
                future: _newsFuture,
                builder: (context, snapshot) {
                  if (snapshot.connectionState == ConnectionState.waiting) {
                    return const Center(child: CircularProgressIndicator());
                  }
                  final list = snapshot.data ?? [];
                  if (list.isEmpty) return const Center(child: Text('Không có tin tức'));
                  return ListView.builder(
                    shrinkWrap: true,
                    physics: const NeverScrollableScrollPhysics(),
                    padding: const EdgeInsets.symmetric(horizontal: 16),
                    itemCount: list.length,
                    itemBuilder: (_, i) => _buildNewsCard(list[i]),
                  );
                },
              ),
              const SizedBox(height: 20),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildMenuCell(BuildContext context, _MenuItem item) {
    return GestureDetector(
      onTap: () {
        if (item.screen != null) {
          _navigate(context, item.screen!);
        } else {
          ScaffoldMessenger.of(context).showSnackBar(
            SnackBar(content: Text('${item.label} đang được phát triển')),
          );
        }
      },
      child: Container(
        decoration: BoxDecoration(
          color: Colors.white,
          borderRadius: BorderRadius.circular(16),
          boxShadow: [BoxShadow(color: Colors.black.withValues(alpha: 0.06), blurRadius: 8, offset: const Offset(0, 2))],
        ),
        child: Stack(
          alignment: Alignment.center,
          children: [
            Column(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                Container(
                  padding: const EdgeInsets.all(12),
                  decoration: BoxDecoration(
                    color: item.color.withValues(alpha: 0.12),
                    shape: BoxShape.circle,
                  ),
                  child: Icon(item.icon, size: 28, color: item.color),
                ),
                const SizedBox(height: 8),
                Text(
                  item.label,
                  textAlign: TextAlign.center,
                  style: const TextStyle(fontSize: 12, fontWeight: FontWeight.w600),
                  maxLines: 1,
                  overflow: TextOverflow.ellipsis,
                ),
              ],
            ),
            if (item.badge > 0)
              Positioned(
                right: 12, top: 12,
                child: Container(
                  padding: const EdgeInsets.all(4),
                  decoration: const BoxDecoration(color: Colors.red, shape: BoxShape.circle),
                  constraints: const BoxConstraints(minWidth: 18, minHeight: 18),
                  child: Text('${item.badge}', 
                    textAlign: TextAlign.center,
                    style: const TextStyle(color: Colors.white, fontSize: 10, fontWeight: FontWeight.bold)),
                ),
              ),
          ],
        ),
      ),
    );
  }

  Widget _buildNewsCard(NewsModel news) {
    return Container(
      margin: const EdgeInsets.only(bottom: 10),
      decoration: BoxDecoration(
        color: Colors.white,
        borderRadius: BorderRadius.circular(12),
        boxShadow: [BoxShadow(color: Colors.black.withValues(alpha: 0.04), blurRadius: 4, offset: const Offset(0, 2))],
      ),
      child: ListTile(
        leading: const CircleAvatar(
          backgroundColor: Color(0xFFE3F2FD),
          child: Icon(Icons.article, color: Color(0xFF1565C0), size: 18),
        ),
        title: Text(news.title, style: const TextStyle(fontWeight: FontWeight.bold, fontSize: 13)),
        subtitle: Text(news.content, maxLines: 2, overflow: TextOverflow.ellipsis, style: const TextStyle(fontSize: 12)),
        trailing: const Icon(Icons.arrow_forward_ios, size: 12, color: Colors.grey),
      ),
    );
  }

  void _navigate(BuildContext ctx, Widget screen) {
    Navigator.push(ctx, MaterialPageRoute(builder: (_) => screen)).then((_) => _loadUnreadCount());
  }

  String _greeting() {
    final hour = DateTime.now().hour;
    if (hour < 12) return 'Chào buổi sáng! ☀️';
    if (hour < 18) return 'Chào buổi chiều! 🌤️';
    return 'Chào buổi tối! 🌙';
  }
}

class _MenuItem {
  final IconData icon;
  final String label;
  final Color color;
  final Widget? screen;
  final int badge;

  _MenuItem(this.icon, this.label, this.color, {this.screen, this.badge = 0});
}
