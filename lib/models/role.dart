class Role {
  final int roleId;
  final String name;

  Role({required this.roleId, required this.name});

  factory Role.fromJson(Map<String, dynamic> json) {
    return Role(
      roleId: json['roleId'],
      name: json['name'],
    );
  }

  Map<String, dynamic> toJson() {
    return {
      'roleId': roleId,
      'name': name,
    };
  }
}
