class UserModel {
  final int id;
  final String facebookId;
  final String name;
  final String? email;
  final String? pictureUrl;

  UserModel({
    required this.id,
    required this.facebookId,
    required this.name,
    this.email,
    this.pictureUrl,
  });

  factory UserModel.fromJson(Map<String, dynamic> json) {
    return UserModel(
      id: json['id'] as int,
      facebookId: json['facebookId'] as String,
      name: json['name'] as String,
      email: json['email'] as String?,
      pictureUrl: json['pictureUrl'] as String?,
    );
  }
}
