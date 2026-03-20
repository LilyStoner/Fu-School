import 'package:hive_flutter/hive_flutter.dart';
import 'package:flutter/foundation.dart';
import 'dart:convert';

class LocalStorageService {
  static const String _boxName = 'fu_school_cache';
  late Box<String> _box;
  bool _initialized = false;

  Future<void> init() async {
    if (_initialized) return;
    await Hive.initFlutter();
    _box = await Hive.openBox<String>(_boxName);
    _initialized = true;
  }

  // Generic save method
  Future<void> save(String key, dynamic data) async {
    if (!_initialized) await init();
    try {
      _box.put(key, jsonEncode(data));
    } catch (e) {
      debugPrint('LocalStorageService.save error: $e');
    }
  }

  // Generic get method
  T? get<T>(String key, T Function(dynamic)? fromJson) {
    if (!_initialized) return null;
    try {
      final jsonString = _box.get(key);
      if (jsonString == null) return null;
      final data = jsonDecode(jsonString);
      return fromJson?.call(data) ?? data as T;
    } catch (e) {
      debugPrint('LocalStorageService.get error: $e');
      return null;
    }
  }

  // Get raw data
  dynamic getRaw(String key) {
    if (!_initialized) return null;
    try {
      final jsonString = _box.get(key);
      if (jsonString == null) return null;
      return jsonDecode(jsonString);
    } catch (e) {
      debugPrint('LocalStorageService.getRaw error: $e');
      return null;
    }
  }

  // Clear all cache
  Future<void> clearAll() async {
    if (!_initialized) await init();
    try {
      await _box.clear();
    } catch (e) {
      debugPrint('LocalStorageService.clearAll error: $e');
    }
  }

  // Delete specific key
  Future<void> delete(String key) async {
    if (!_initialized) await init();
    try {
      await _box.delete(key);
    } catch (e) {
      debugPrint('LocalStorageService.delete error: $e');
    }
  }

  // Check if key exists
  bool exists(String key) {
    if (!_initialized) return false;
    return _box.containsKey(key);
  }
}
