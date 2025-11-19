// lib/providers/cart_provider.dart
import 'package:flutter/foundation.dart';
import '../models/cart_item.dart';
import '../models/food.dart';

class CartProvider with ChangeNotifier {
  final List<CartItem> _items = [];

  List<CartItem> get items => _items;

  int get itemCount => _items.fold(0, (sum, item) => sum + item.quantity);

  double get totalAmount => _items.fold(0, (sum, item) => sum + item.totalPrice);

  void addItem(Food food) {
    final existingIndex = _items.indexWhere((item) => item.food.foodId == food.foodId);
    
    if (existingIndex >= 0) {
      _items[existingIndex].quantity++;
    } else {
    _items.add(CartItem(
      cartId: 0, // tạm thời
      userId: 0, // tạm thời
      food: food,
    ));
    }
    notifyListeners();
  }

  void removeItem(int foodId) {
    _items.removeWhere((item) => item.food.foodId == foodId);
    notifyListeners();
  }

  void updateQuantity(int foodId, int quantity) {
    final index = _items.indexWhere((item) => item.food.foodId == foodId);
    if (index >= 0) {
      if (quantity <= 0) {
        _items.removeAt(index);
      } else {
        _items[index].quantity = quantity;
      }
      notifyListeners();
    }
  }

  void clear() {
    _items.clear();
    notifyListeners();
  }
}