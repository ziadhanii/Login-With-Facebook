import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/user_model.dart';

class ApiService {
  static const String baseUrl = 'http://YOUR_BACKEND_URL:5000';

  final String? _token;

  ApiService(this._token);

  Map<String, String> get _headers => {
        'Content-Type': 'application/json',
        if (_token != null) 'Authorization': 'Bearer $_token',
      };

  Future<Map<String, dynamic>> loginWithFacebook(String accessToken) async {
    final response = await http.post(
      Uri.parse('$baseUrl/api/auth/facebook'),
      headers: _headers,
      body: jsonEncode({'accessToken': accessToken}),
    );

    if (response.statusCode == 200) {
      return jsonDecode(response.body) as Map<String, dynamic>;
    }

    final error = jsonDecode(response.body);
    throw Exception(error['message'] ?? 'Login failed');
  }

  Future<UserModel> getMe() async {
    final response = await http.get(
      Uri.parse('$baseUrl/api/me'),
      headers: _headers,
    );

    if (response.statusCode == 200) {
      return UserModel.fromJson(jsonDecode(response.body));
    }

    throw Exception('Failed to fetch user: ${response.statusCode}');
  }
}
