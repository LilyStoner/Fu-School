import 'package:Fu_Educaize/screens/login.dart';
import 'package:flutter/material.dart';
import 'package:hive_flutter/hive_flutter.dart';

void main() async {
  // Initialize Hive for local storage (offline support)
  await Hive.initFlutter();
  
  runApp(
    const MaterialApp(
      title: 'My app',
      home: LoginScreen(),
      debugShowCheckedModeBanner: false,
    ),
  );
}