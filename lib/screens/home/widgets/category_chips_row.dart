// lib/screens/home/widgets/category_chips_row.dart
import 'package:flutter/material.dart';

class CategoryChipsRow extends StatelessWidget {
  const CategoryChipsRow({super.key});

  Widget _buildChip(IconData icon, String label, Color color) {
    return Container(
      margin: const EdgeInsets.symmetric(horizontal: 4),
      child: InkWell(
        borderRadius: BorderRadius.circular(20),
        onTap: () {}, // TODO: lọc theo danh mục
        child: Container(
          padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 8),
          decoration: BoxDecoration(
            color: Colors.white,
            borderRadius: BorderRadius.circular(20),
            border: Border.all(color: color.withOpacity(0.3)),
            boxShadow: [BoxShadow(color: Colors.grey.withValues(alpha: 0.1), blurRadius: 3, offset: const Offset(0, 2))],
          ),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Container(padding: const EdgeInsets.all(8), decoration: BoxDecoration(color: color.withValues(alpha: 0.1), shape: BoxShape.circle), child: Icon(icon, color: color, size: 24)),
              const SizedBox(height: 4),
              Text(label, style: TextStyle(fontSize: 12, fontWeight: FontWeight.w600, color: Colors.grey[700])),
            ],
          ),
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return SliverToBoxAdapter(
      child: SizedBox(
        height: 100,
        child: ListView(
          scrollDirection: Axis.horizontal,
          padding: const EdgeInsets.symmetric(horizontal: 12),
          children: [
            _buildChip(Icons.restaurant, 'Tất cả', Colors.orange),
            _buildChip(Icons.rice_bowl, 'Cơm', Colors.red),
            _buildChip(Icons.ramen_dining, 'Phở', Colors.blue),
            _buildChip(Icons.fastfood, 'Burger', Colors.green),
            _buildChip(Icons.local_pizza, 'Pizza', Colors.purple),
            _buildChip(Icons.coffee, 'Đồ uống', Colors.brown),
          ],
        ),
      ),
    );
  }
}