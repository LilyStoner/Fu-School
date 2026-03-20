import 'package:connectivity_plus/connectivity_plus.dart';

class ConnectivityService {
  static final ConnectivityService _instance = ConnectivityService._internal();
  final Connectivity _connectivity = Connectivity();

  ConnectivityService._internal();

  factory ConnectivityService() {
    return _instance;
  }

  Future<bool> isOnline() async {
    try {
      final result = await _connectivity.checkConnectivity();
      // In newer versions of connectivity_plus, checkConnectivity() returns a single ConnectivityResult
      return result != ConnectivityResult.none;
    } catch (e) {
      return false;
    }
  }

  // Listen to connectivity changes
  Stream<bool> onConnectivityChanged() {
    return _connectivity.onConnectivityChanged.map((result) {
      return result != ConnectivityResult.none;
    });
  }
}
