// lib/main.dart
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'package:shared_preferences/shared_preferences.dart';

import 'providers/cart_provider.dart';
import 'services/api_service.dart';

import 'screens/login_screen.dart';
import 'screens/home/home_screen.dart';

void main() async {
  // Đảm bảo Flutter binding đã sẵn sàng trước khi dùng async
  WidgetsFlutterBinding.ensureInitialized();

  // Tải token từ SharedPreferences (nếu có)
  await ApiService.loadToken();

  runApp(
    MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_) => CartProvider()),
        // Bạn có thể thêm các provider khác ở đây sau này
      ],
      child: const MyApp(),
    ),
  );
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  // Kiểm tra token có hợp lệ không → lấy userId nếu có
  Future<int> _checkAuthStatus() async {
if (ApiService.token == null || ApiService.token!.isEmpty) {
      return 0; // Không có token → về Login
    }

    try {
      // Gọi API profile để xác thực token còn sống không
      final profile = await ApiService.getProfile();
      final userId = profile['userId'] as int?;
      return userId ?? 0;
    } catch (e) {
      // Token hết hạn hoặc lỗi → xóa token và về Login
      await ApiService.clearToken();
      return 0;
    }
  }

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Food Delivery',
      debugShowCheckedModeBanner: false,
      theme: ThemeData(
        primarySwatch: Colors.orange,
        fontFamily: 'Poppins', // Nếu bạn dùng Google Fonts, thêm vào pubspec.yaml
        useMaterial3: true,
        colorScheme: ColorScheme.fromSeed(seedColor: Colors.orange),
        scaffoldBackgroundColor: Colors.grey[50],
      ),
      home: FutureBuilder<int>(
        future: _checkAuthStatus(),
        builder: (context, snapshot) {
          // Đang kiểm tra token
          if (snapshot.connectionState == ConnectionState.waiting) {
            return const Scaffold(
              body: Center(
                child: Column(
                  mainAxisAlignment: MainAxisAlignment.center,
                  children: [
                    CircularProgressIndicator(
                      valueColor: AlwaysStoppedAnimation<Color>(Colors.orange),
                      strokeWidth: 5,
                    ),
                    SizedBox(height: 24),
                    Text(
                      'Đang tải ứng dụng...',
                      style: TextStyle(fontSize: 16, color: Colors.grey),
                    ),
                  ],
                ),
              ),
            );
          }

          // Đã có kết quả
          final userId = snapshot.data ?? 0;

          if (userId == 0) {
            return const LoginScreen();
          } else {
            return HomeScreen(userId: userId);
          }
        },
      ),
    );
  }
}