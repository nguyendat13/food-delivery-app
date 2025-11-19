import 'food.dart';

class CartItem {
  final int cartId;
  final int userId;
  final Food food;
  int quantity;

  CartItem({
    required this.cartId,
    required this.userId,
    required this.food,
    this.quantity = 1,
  });

  double get totalPrice => food.price * quantity;
}
