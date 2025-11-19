// lib/screens/home/home_screen.dart
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../../models/restaurant.dart';
import '../../services/api_service.dart';
import '../../providers/cart_provider.dart';

import '../restaurant_detail_screen.dart';
import '../../screens/cart_screen.dart';        // giữ lại vì dùng trong HomeAppBar
import '../../screens/profile_screen.dart';     // giữ lại vì dùng trong HomeAppBar

// BỎ 2 dòng này vì không dùng nữa:
// import '../login_screen.dart';
// import '../register_screen.dart';

import 'widgets/home_app_bar.dart';
import 'widgets/search_bar.dart';
import 'widgets/category_chips_row.dart';
import 'widgets/guest_login_banner.dart';
import 'widgets/restaurant_list.dart';
import 'widgets/drawer_menu.dart';

class HomeScreen extends StatefulWidget {
  final int userId;
  const HomeScreen({super.key, required this.userId});

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  List<Restaurant> _restaurants = [];
  bool _isLoading = true;
  String _searchQuery = '';
  Map<String, dynamic>? _profile;

  @override
  void initState() {
    super.initState();
    _loadData();
  }

  Future<void> _loadData() async {
    await _loadRestaurants();
    if (widget.userId != 0) await _loadUserProfile();
  }

  Future<void> _loadRestaurants() async {
    setState(() => _isLoading = true);
    try {
      final restaurants = await ApiService.getRestaurants();
      setState(() {
        _restaurants = restaurants;
        _isLoading = false;
      });
    } catch (e) {
      setState(() => _isLoading = false);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Lỗi tải dữ liệu: $e'), backgroundColor: Colors.red),
        );
      }
    }
  }

  Future<void> _loadUserProfile() async {
    try {
      await ApiService.loadToken();
      final profile = await ApiService.getProfile();
      setState(() => _profile = profile);
    } catch (e) {
      debugPrint('Lỗi tải profile: $e');
    }
  }

  List<Restaurant> get _filteredRestaurants {
    if (_searchQuery.isEmpty) return _restaurants;
    final query = _searchQuery.toLowerCase();
    return _restaurants.where((r) =>
        r.name.toLowerCase().contains(query) ||
        r.address.toLowerCase().contains(query)).toList();
  }

  void _onSearchChanged(String value) => setState(() => _searchQuery = value);

  void _onRestaurantTap(Restaurant restaurant) {
    Navigator.push(
      context,
      MaterialPageRoute(builder: (_) => RestaurantDetailScreen(restaurant: restaurant)),
    );
  }

  @override
  Widget build(BuildContext context) {
    final cartItemCount = Provider.of<CartProvider>(context).itemCount;

    return Scaffold(
      backgroundColor: Colors.grey[100],
      drawer: widget.userId != 0
          ? DrawerMenu(
              profile: _profile,
              userId: widget.userId,
              onLogoutSuccess: _loadData,
            )
          : null,
      body: CustomScrollView(
        slivers: [
          HomeAppBar(
            userId: widget.userId,
            profile: _profile,
            cartItemCount: cartItemCount,
          ),
          SearchBarWidget(query: _searchQuery, onChanged: _onSearchChanged),
          const CategoryChipsRow(),
          const SliverToBoxAdapter(
            child: Padding(
              padding: EdgeInsets.fromLTRB(16, 16, 16, 8),
              child: Text('Nhà hàng gần bạn', style: TextStyle(fontSize: 20, fontWeight: FontWeight.bold)),
            ),
          ),
          if (widget.userId == 0) const GuestLoginBanner(),
          RestaurantList(
            isLoading: _isLoading,
            restaurants: _filteredRestaurants,
            onRestaurantTap: _onRestaurantTap,
          ),
        ],
      ),
    );
  }
}