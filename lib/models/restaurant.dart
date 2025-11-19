class Restaurant {
  final int restaurantId;
  final int ownerId;
  final String name;
  final String address;
  final String phone;
  final String? description;
  final String? imageUrl;
  final double rating;
  final int deliveryTime;
  final double deliveryFee;
  final bool isOpen;

  Restaurant({
    required this.restaurantId,
    required this.ownerId,
    required this.name,
    required this.address,
    required this.phone,
    this.description,
    this.imageUrl,
    this.rating = 0,
    this.deliveryTime = 30,
    this.deliveryFee = 0,
    this.isOpen = true,
  });

  factory Restaurant.fromJson(Map<String, dynamic> json) {
    return Restaurant(
      restaurantId: json['restaurantId'],
      ownerId: json['ownerId'],
      name: json['name'],
      address: json['address'],
      phone: json['phone'],
      description: json['description'],
      imageUrl: json['imageUrl'],
      rating: (json['rating'] ?? 0).toDouble(),
      deliveryTime: json['deliveryTime'] ?? 30,
      deliveryFee: (json['deliveryFee'] ?? 0).toDouble(),
      isOpen: json['isOpen'] ?? true,
    );
  }
}
