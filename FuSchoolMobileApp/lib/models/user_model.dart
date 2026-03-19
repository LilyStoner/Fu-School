class UserModel {
  final int userId;
  final String phone;
  final String? fullName;
  final String? email;
  final String? avatarUrl;
  final List<String> roles;

  UserModel({
    required this.userId,
    required this.phone,
    this.fullName,
    this.email,
    this.avatarUrl,
    required this.roles,
  });

  factory UserModel.fromJson(Map<String, dynamic> json) {
    return UserModel(
      userId: json['userId'],
      phone: json['phone'],
      fullName: json['fullName'],
      email: json['email'],
      avatarUrl: json['avatarUrl'],
      roles: List<String>.from(json['roles'] ?? []),
    );
  }

  bool hasRole(String role) => roles.contains(role);
  bool get isStudent => hasRole('Student');
  bool get isTeacher => hasRole('Teacher');
  bool get isAdmin => hasRole('Admin');
  bool get isParent => hasRole('Parent');

  String get displayRole {
    if (isAdmin) return 'Quản trị viên';
    if (isTeacher) return 'Giáo viên';
    if (isStudent) return 'Học sinh';
    if (isParent) return 'Phụ huynh';
    return 'Người dùng';
  }
}
