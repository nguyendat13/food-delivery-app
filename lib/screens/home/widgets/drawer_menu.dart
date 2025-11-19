// lib/screens/home/widgets/drawer_menu.dart
import 'package:flutter/material.dart';
import '../../../services/api_service.dart';
import '../../login_screen.dart';
import '../../profile_screen.dart';

class DrawerMenu extends StatelessWidget {
  final Map<String, dynamic>? profile;
  final int userId;
  final VoidCallback onLogoutSuccess;

  const DrawerMenu({super.key, required this.profile, required this.userId, required this.onLogoutSuccess});

  Future<void> _logout(BuildContext context) async {
    final confirm = await showDialog<bool>(
      context: context,
      builder: (_) => AlertDialog(
        title: const Text('Xác nhận đăng xuất'),
        content: const Text('Bạn có chắc muốn đăng xuất?'),
        actions: [
          TextButton(onPressed: () => Navigator.pop(context, false), child: const Text('Hủy')),
          TextButton(onPressed: () => Navigator.pop(context, true), style: TextButton.styleFrom(foregroundColor: Colors.red), child: const Text('Đăng xuất')),
        ],
      ),
    );

    if (confirm == true) {
      await ApiService.clearToken();
      onLogoutSuccess();
      if (context.mounted) {
        Navigator.pushAndRemoveUntil(context, MaterialPageRoute(builder: (_) => const LoginScreen()), (route) => false);
      }
    }
  }

  String _getInitials(String? name) {
    if (name == null || name.isEmpty) return 'U';
    final parts = name.trim().split(' ');
    if (parts.length == 1) return parts[0][0].toUpperCase();
    return '${parts[0][0]}${parts.last[0]}'.toUpperCase();
  }

  @override
  Widget build(BuildContext context) {
    return Drawer(
      child: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topCenter,
            end: Alignment.bottomCenter,
            colors: [Color(0xFFFF8A65), Colors.white],
            stops: [0.3, 0.3],
          ),
        ),
        child: Column(
          children: [
            Container(
              padding: const EdgeInsets.fromLTRB(20, 60, 20, 20),
              child: Column(
                children: [
                  CircleAvatar(radius: 40, backgroundColor: Colors.white, child: Text(_getInitials(profile?['fullName']), style: TextStyle(fontSize: 32, fontWeight: FontWeight.bold, color: Colors.orange.shade600))),
                  const SizedBox(height: 12),
                  Text(profile?['fullName'] ?? 'User', style: const TextStyle(fontSize: 20, fontWeight: FontWeight.bold, color: Colors.white)),
                  Text(profile?['email'] ?? '', style: TextStyle(fontSize: 14, color: Colors.white.withValues(alpha: 0.9))),
                ],
              ),
            ),
            Expanded(
              child: Container(
                color: Colors.white,
                child: ListView(
                  padding: EdgeInsets.zero,
                  children: [
                    _item(Icons.home_outlined, 'Trang chủ', () => Navigator.pop(context)),
                    _item(Icons.person_outline, 'Thông tin cá nhân', () {
                      Navigator.pop(context);
                      Navigator.push(context, MaterialPageRoute(builder: (_) => ProfileScreen(userId: userId)));
                    }),
                    _item(Icons.receipt_long_outlined, 'Đơn hàng của tôi', () => ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Tính năng đang phát triển')))),
                    _item(Icons.favorite_outline, 'Yêu thích', () => ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Tính năng đang phát triển')))),
                    _item(Icons.settings_outlined, 'Cài đặt', () => ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Tính năng đang phát triển')))),
                    const Divider(),
                    _item(Icons.help_outline, 'Trợ giúp', () => ScaffoldMessenger.of(context).showSnackBar(const SnackBar(content: Text('Tính năng đang phát triển')))),
                    _item(Icons.logout, 'Đăng xuất', () => _logout(context), color: Colors.red),
                  ],
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _item(IconData icon, String title, VoidCallback onTap, {Color? color}) {
    return ListTile(
      leading: Icon(icon, color: color ?? Colors.grey[700]),
      title: Text(title, style: TextStyle(color: color ?? Colors.grey[800], fontWeight: FontWeight.w500)),
      onTap: onTap,
    );
  }
}