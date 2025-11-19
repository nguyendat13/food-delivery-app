class Food {
  final int foodId;
  final int restaurantId;
  final int categoryId;
  final String name;
  final String? description;
  final double price;
  final String? imageUrl;
  final bool isAvailable;
  final double rating;

  Food({
    required this.foodId,
    required this.restaurantId,
    required this.categoryId,
    required this.name,
    this.description,
    required this.price,
    this.imageUrl,
    this.isAvailable = true,
    this.rating = 0,
  });

  factory Food.fromJson(Map<String, dynamic> json) {
    return Food(
      foodId: json['foodId'],
      restaurantId: json['restaurantId'],
      categoryId: json['categoryId'],
      name: json['name'],
      description: json['description'],
      price: (json['price']).toDouble(),
      imageUrl: json['imageUrl'],
      isAvailable: json['isAvailable'] ?? true,
      rating: (json['rating'] ?? 0).toDouble(),
    );
  }
}
