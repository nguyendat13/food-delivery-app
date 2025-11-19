class Category {
  final int categoryId;
  final String name;
  final String? imageUrl;
  final int displayOrder;

  Category({
    required this.categoryId,
    required this.name,
    this.imageUrl,
    this.displayOrder = 0,
  });

  factory Category.fromJson(Map<String, dynamic> json) {
    return Category(
      categoryId: json['categoryId'],
      name: json['name'],
      imageUrl: json['imageUrl'],
      displayOrder: json['displayOrder'] ?? 0,
    );
  }

  Map<String, dynamic> toJson() => {
        'categoryId': categoryId,
        'name': name,
        'imageUrl': imageUrl,
        'displayOrder': displayOrder,
      };
}
