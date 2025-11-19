// lib/screens/home/widgets/home_app_bar.dart
import 'package:flutter/material.dart';
import '../../cart_screen.dart';
import '../../profile_screen.dart';

class HomeAppBar extends StatelessWidget {
  final int userId;
  final Map<String, dynamic>? profile;
  final int cartItemCount;

  const HomeAppBar({
    super.key,
    required this.userId,
    required this.profile,
    required this.cartItemCount,
  });

  String _getInitials(String? name) {
    if (name == null || name.isEmpty) return 'U';
    final parts = name.trim().split(' ');
    if (parts.length == 1) return parts[0][0].toUpperCase();
    return '${parts[0][0]}${parts.last[0]}'.toUpperCase();
  }

  @override
  Widget build(BuildContext context) {
    return SliverAppBar(
      expandedHeight: 200,
      floating: false,
      pinned: true,
      flexibleSpace: FlexibleSpaceBar(
        title: const Text(
          'Food Delivery',
          style: TextStyle(fontWeight: FontWeight.bold, shadows: [
            Shadow(offset: Offset(0, 1), blurRadius: 3.0, color: Color.fromARGB(128, 0, 0, 0)),
          ]),
        ),
        background: Container(
          decoration: const BoxDecoration(
            gradient: LinearGradient(
              begin: Alignment.topLeft,
              end: Alignment.bottomRight,
              colors: [Color(0xFFFF8A65), Color(0xFFF4511E)],
            ),
          ),
          child: Stack(
            children: [
              Positioned(
                right: -50,
                top: -50,
                child: Icon(Icons.restaurant_menu, size: 200, color: Colors.white.withValues(alpha: 0.1)),
              ),
            ],
          ),
        ),
      ),
      actions: [
        if (userId != 0)
          IconButton(
            icon: Container(
              padding: const EdgeInsets.all(2),
              decoration: BoxDecoration(
                color: Colors.white.withValues(alpha: 0.2),
                shape: BoxShape.circle,
                border: Border.all(color: Colors.white.withValues(alpha: 0.5), width: 2),
              ),
              child: CircleAvatar(
                radius: 16,
                backgroundColor: Colors.white,
                child: Text(
                  _getInitials(profile?['fullName']),
                  style: TextStyle(color: Colors.orange.shade600, fontSize: 14, fontWeight: FontWeight.bold),
                ),
              ),
            ),
            onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => ProfileScreen(userId: userId))),
          ),

        // Cart
        Stack(
          children: [
            IconButton(
              icon: const Icon(Icons.shopping_cart),
              onPressed: () => Navigator.push(context, MaterialPageRoute(builder: (_) => CartScreen(userId: userId))),
            ),
            if (cartItemCount > 0)
              Positioned(
                right: 8,
                top: 8,
                child: Container(
                  padding: const EdgeInsets.all(4),
                  decoration: const BoxDecoration(color: Colors.red, borderRadius: BorderRadius.all(Radius.circular(10))),
                  constraints: const BoxConstraints(minWidth: 18, minHeight: 18),
                  child: Text('$cartItemCount', style: const TextStyle(color: Colors.white, fontSize: 11, fontWeight: FontWeight.bold), textAlign: TextAlign.center),
                ),
              ),
          ],
        ),
      ],
    );
  }
}