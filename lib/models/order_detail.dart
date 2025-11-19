import 'food.dart';

class OrderDetail {
  final int? orderDetailId; // nullable
  final int? orderId;       // nullable
  final int foodId;
  final int quantity;
  final double price;
  final String? notes;
  final Food? food;

  OrderDetail({
    this.orderDetailId,
    this.orderId,
    required this.foodId,
    required this.quantity,
    required this.price,
    this.notes,
    this.food,
  });

  factory OrderDetail.fromJson(Map<String, dynamic> json) {
    return OrderDetail(
      orderDetailId: json['orderDetailId'],
      orderId: json['orderId'],
      foodId: json['foodId'],
      quantity: json['quantity'],
      price: (json['price']).toDouble(),
      notes: json['notes'],
      food: json['food'] != null ? Food.fromJson(json['food']) : null,
    );
  }

  Map<String, dynamic> toJson() => {
        'foodId': foodId,
        'quantity': quantity,
        'price': price,
        'notes': notes,
      };
}
