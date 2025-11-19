// lib/screens/home/widgets/restaurant_list.dart
import 'package:flutter/material.dart';
import '../../../models/restaurant.dart';
import 'restaurant_card.dart';

class RestaurantList extends StatelessWidget {
  final bool isLoading;
  final List<Restaurant> restaurants;
  final void Function(Restaurant) onRestaurantTap;

  const RestaurantList({
    super.key,
    required this.isLoading,
    required this.restaurants,
    required this.onRestaurantTap,
  });

  @override
  Widget build(BuildContext context) {
    if (isLoading) {
      return const SliverFillRemaining(child: Center(child: CircularProgressIndicator()));
    }

    if (restaurants.isEmpty) {
      return SliverFillRemaining(
        child: Center(
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              Icon(Icons.search_off, size: 80, color: Colors.grey[400]),
              const SizedBox(height: 16),
              Text('Không tìm thấy nhà hàng', style: TextStyle(fontSize: 18, color: Colors.grey[600])),
            ],
          ),
        ),
      );
    }

    return SliverPadding(
      padding: const EdgeInsets.symmetric(horizontal: 16),
      sliver: SliverList(
        delegate: SliverChildBuilderDelegate(
          (context, index) => RestaurantCard(
            restaurant: restaurants[index],
            onTap: () => onRestaurantTap(restaurants[index]),
          ),
          childCount: restaurants.length,
        ),
      ),
    );
  }
}