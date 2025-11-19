import 'order_detail.dart';

class Order {
  final int? orderId;
  final int customerId;
  final int restaurantId;
  final int? driverId;
  final String deliveryAddress;
  final double totalAmount;
  final double deliveryFee;
  final String status;
  final String paymentMethod;
  final String paymentStatus;
  final DateTime orderDate;
  final DateTime? deliveredAt;
  final String? notes;
  final List<OrderDetail> orderDetails;

  Order({
    this.orderId,
    required this.customerId,
    required this.restaurantId,
    this.driverId,
    required this.deliveryAddress,
    required this.totalAmount,
    required this.deliveryFee,
    required this.status,
    required this.paymentMethod,
    required this.paymentStatus,
    required this.orderDate,
    this.deliveredAt,
    this.notes,
    required this.orderDetails,
  });

  factory Order.fromJson(Map<String, dynamic> json) {
    return Order(
      orderId: json['orderId'],
      customerId: json['customerId'],
      restaurantId: json['restaurantId'],
      driverId: json['driverId'],
      deliveryAddress: json['deliveryAddress'],
      totalAmount: (json['totalAmount']).toDouble(),
      deliveryFee: (json['deliveryFee']).toDouble(),
      status: json['status'],
      paymentMethod: json['paymentMethod'],
      paymentStatus: json['paymentStatus'],
      orderDate: DateTime.parse(json['orderDate']),
      deliveredAt: json['deliveredAt'] != null ? DateTime.parse(json['deliveredAt']) : null,
      notes: json['notes'],
      orderDetails: (json['orderDetails'] as List)
          .map((e) => OrderDetail.fromJson(e))
          .toList(),
    );
  }

  Map<String, dynamic> toJson() => {
        'customerId': customerId,
        'restaurantId': restaurantId,
        'deliveryAddress': deliveryAddress,
        'totalAmount': totalAmount,
        'deliveryFee': deliveryFee,
        'status': status,
        'paymentMethod': paymentMethod,
        'paymentStatus': paymentStatus,
        'orderDate': orderDate.toIso8601String(),
        'notes': notes,
        'orderDetails': orderDetails.map((e) => e.toJson()).toList(),
      };
}