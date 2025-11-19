// lib/services/api_service.dart

import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:shared_preferences/shared_preferences.dart';
import '../models/role.dart';
import '../models/category.dart';
import '../models/restaurant.dart';
import '../models/food.dart';
import '../models/order.dart';

class ApiService {
  static const String baseUrl = 'http://localhost:5146/api';

  static String? _token;

  // Getter công khai để lấy token
  static String? get token => _token;

  static Future<void> saveToken(String token) async {
    _token = token;
    final prefs = await SharedPreferences.getInstance();
    await prefs.setString('auth_token', token);
  }

  static Future<void> loadToken() async {
    final prefs = await SharedPreferences.getInstance();
    _token = prefs.getString('auth_token');
  }

  static Future<void> clearToken() async {
    _token = null;
    final prefs = await SharedPreferences.getInstance();
    await prefs.remove('auth_token');
  }

  static Map<String, String> _headers() {
    return {
      'Content-Type': 'application/json',
      if (_token != null) 'Authorization': 'Bearer $_token',
    };
  }
  // -------------------------------------------------------
  // AUTH API
  // -------------------------------------------------------

 static Future<Map<String, dynamic>> login(String email, String password) async {
  final response = await http.post(
    Uri.parse('$baseUrl/Auth/login'),
    headers: {'Content-Type': 'application/json'},
    body: jsonEncode({'email': email, 'password': password}),
  );

  if (response.statusCode == 200) {
    final data = jsonDecode(response.body);
    await saveToken(data['token']); // Lưu JWT

    // Trả về data chứa userId + token
    return {
      'userId': data['userId'], // UserId từ AuthResponseDTO
      'token': data['token'],
      'roleId': data['roleId'],
      'roleName': data['roleName'],
      'fullName': data['fullName'],
      'email': data['email'],
    };
  } else {
    throw Exception('Đăng nhập thất bại: ${response.body}');
  }
}


  static Future<Map<String, dynamic>> register({
    required String fullName,
    required String email,
    required String phone,
    required String password,
    required int roleId,
    String? address,
  }) async {
    final response = await http.post(
      Uri.parse('$baseUrl/Auth/register'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'fullName': fullName,
        'email': email,
        'phone': phone,
        'password': password,
        'roleId': roleId,
        'address': address
      }),
    );

    if (response.statusCode == 200) {
      final data = jsonDecode(response.body);
      await saveToken(data["token"]);
      return data;
    } else {
      throw Exception('Đăng ký thất bại');
    }
  }

  static Future<Map<String, dynamic>> getProfile() async {
    final response = await http.get(
      Uri.parse('$baseUrl/Auth/profile'),
      headers: _headers(),
    );

    if (response.statusCode == 200) {
      return jsonDecode(response.body);
    } else {
      throw Exception("Không thể tải profile");
    }
  }

  // -------------------------------------------------------
  // ROLE API
  // -------------------------------------------------------
  static Future<List<Role>> getRoles() async {
    final response = await http.get(
      Uri.parse('$baseUrl/Roles'),
      headers: _headers(),
    );

    if (response.statusCode == 200) {
      List list = jsonDecode(response.body);
      return list.map((e) => Role.fromJson(e)).toList();
    } else {
      throw Exception("Không tải được danh sách Role");
    }
  }

  // -------------------------------------------------------
  // RESTAURANTS API
  // -------------------------------------------------------

  static Future<List<Restaurant>> getRestaurants() async {
    final response = await http.get(
      Uri.parse('$baseUrl/Restaurants'),
      headers: _headers(),
    );

    if (response.statusCode == 200) {
      List list = jsonDecode(response.body);
      return list.map((e) => Restaurant.fromJson(e)).toList();
    } else {
      throw Exception("Không tải được danh sách nhà hàng");
    }
  }

  static Future<List<Restaurant>> getRestaurantsByOwner(int ownerId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/Restaurants/Owner/$ownerId'),
      headers: _headers(),
    );

    if (response.statusCode == 200) {
      List list = jsonDecode(response.body);
      return list.map((e) => Restaurant.fromJson(e)).toList();
    } else {
      throw Exception("Không tải được nhà hàng của chủ");
    }
  }

  // -------------------------------------------------------
  // FOOD API
  // -------------------------------------------------------

  static Future<List<Food>> getFoods() async {
    final response = await http.get(
      Uri.parse('$baseUrl/Foods'),
      headers: _headers(),
    );

    if (response.statusCode == 200) {
      List list = jsonDecode(response.body);
      return list.map((e) => Food.fromJson(e)).toList();
    } else {
      throw Exception("Không tải được món ăn");
    }
  }

  static Future<List<Food>> getFoodsByRestaurant(int restaurantId) async {
    final response = await http.get(
      Uri.parse('$baseUrl/Foods/Restaurant/$restaurantId'),
      headers: _headers(),
    );

    if (response.statusCode == 200) {
      List list = jsonDecode(response.body);
      return list.map((e) => Food.fromJson(e)).toList();
    } else {
      throw Exception("Không tải được danh sách món ăn của nhà hàng");
    }
  }

  // -------------------------------------------------------
  // ORDER API
  // -------------------------------------------------------

  static Future<Order> createOrder(Order order) async {
    final response = await http.post(
      Uri.parse('$baseUrl/Orders'),
      headers: _headers(),
      body: jsonEncode(order.toJson()),
    );

    if (response.statusCode == 201) {
      return Order.fromJson(jsonDecode(response.body));
    } else {
      throw Exception("Không thể tạo đơn hàng");
    }
  }

  static Future<List<Order>> getUserOrders(int userId) async {
    final response =
        await http.get(Uri.parse('$baseUrl/Orders/User/$userId'), headers: _headers());

    if (response.statusCode == 200) {
      List list = jsonDecode(response.body);
      return list.map((e) => Order.fromJson(e)).toList();
    } else {
      throw Exception("Không tải được đơn hàng của user");
    }
  }
  // ---------------- CATEGORY --------------------
static Future<List<Category>> getCategories() async {
  final response = await http.get(
    Uri.parse('$baseUrl/Categories'),
    headers: _headers(),
  );
  if (response.statusCode == 200) {
    List list = jsonDecode(response.body);
    return list.map((e) => Category.fromJson(e)).toList();
  } else {
    throw Exception("Không tải được danh sách Category");
  }
}

static Future<Category> getCategoryById(int id) async {
  final response = await http.get(
    Uri.parse('$baseUrl/Categories/$id'),
    headers: _headers(),
  );
  if (response.statusCode == 200) {
    return Category.fromJson(jsonDecode(response.body));
  } else {
    throw Exception("Không tải được Category");
  }
}

static Future<Category> createCategory(Category category) async {
  final response = await http.post(
    Uri.parse('$baseUrl/Categories'),
    headers: _headers(),
    body: jsonEncode(category.toJson()),
  );
  if (response.statusCode == 201) {
    return Category.fromJson(jsonDecode(response.body));
  } else {
    throw Exception("Không thể tạo Category");
  }
}

static Future<void> updateCategory(int id, Category category) async {
  final response = await http.put(
    Uri.parse('$baseUrl/Categories/$id'),
    headers: _headers(),
    body: jsonEncode(category.toJson()),
  );
  if (response.statusCode != 204) {
    throw Exception("Không thể cập nhật Category");
  }
}

static Future<void> deleteCategory(int id) async {
  final response = await http.delete(
    Uri.parse('$baseUrl/Categories/$id'),
    headers: _headers(),
  );
  if (response.statusCode != 204) {
    throw Exception("Không thể xóa Category");
  }
}

}
