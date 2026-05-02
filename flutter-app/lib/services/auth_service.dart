import 'package:flutter_facebook_auth/flutter_facebook_auth.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'api_service.dart';
import '../models/user_model.dart';

class AuthService {
  static const String _tokenKey = 'jwt_token';

  final FlutterSecureStorage _storage = const FlutterSecureStorage();

  Future<String?> getStoredToken() async {
    return await _storage.read(key: _tokenKey);
  }

  Future<void> _saveToken(String token) async {
    await _storage.write(key: _tokenKey, value: token);
  }

  Future<void> clearToken() async {
    await _storage.delete(key: _tokenKey);
  }

  Future<Map<String, dynamic>> loginWithFacebook() async {
    final loginResult = await FacebookAuth.instance.login(
      permissions: ['email', 'public_profile'],
    );

    if (loginResult.status != LoginStatus.success) {
      throw Exception('Facebook login failed: ${loginResult.message}');
    }

    final accessToken = loginResult.accessToken!.tokenString;

    final apiService = ApiService(null);
    final response = await apiService.loginWithFacebook(accessToken);

    final jwt = response['token'] as String;
    await _saveToken(jwt);

    final user = UserModel.fromJson(response['user'] as Map<String, dynamic>);
    return {'token': jwt, 'user': user};
  }

  Future<UserModel> getMe() async {
    final token = await getStoredToken();
    if (token == null) throw Exception('Not authenticated');

    final apiService = ApiService(token);
    return await apiService.getMe();
  }

  Future<void> logout() async {
    await FacebookAuth.instance.logOut();
    await clearToken();
  }

  Future<bool> isLoggedIn() async {
    final token = await getStoredToken();
    return token != null;
  }
}
