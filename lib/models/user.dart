import 'role.dart';

class User {
  final int userId;
  final String fullName;
  final String email;
  final String phone;
  final String passwordHash;
  final String? address;
  final int roleId;
  final Role role;

  User({
    required this.userId,
    required this.fullName,
    required this.email,
    required this.phone,
    required this.passwordHash,
    this.address,
    required this.roleId,
    required this.role,
  });

  factory User.fromJson(Map<String, dynamic> json) {
    return User(
      userId: json['userId'],
      fullName: json['fullName'],
      email: json['email'],
      phone: json['phone'],
      passwordHash: json['passwordHash'],
      address: json['address'],
      roleId: json['roleId'],
      role: Role.fromJson(json['role']),
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'userId': userId,
      'fullName': fullName,
      'email': email,
      'phone': phone,
      'passwordHash': passwordHash,
      'address': address,
      'roleId': roleId,
    };
  }
}
