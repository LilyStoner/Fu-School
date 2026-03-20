# Offline Support Implementation

## Overview
Thêm offline support cho ứng dụng Flutter Fu-School bằng cách sử dụng:
- **Hive** - Local storage để cache dữ liệu
- **Connectivity Plus** - Kiểm tra trạng thái kết nối internet
- **ApiService Enhancement** - Tự động cache và fallback

## Features

### 1. Automatic Data Caching
- Tất cả GET requests được cache tự động vào local storage
- Khi online: fetch từ API, cache lại, return kết quả
- Khi offline: return cached data nếu có

### 2. Smart Data Loading
- Kiểm tra kết nối internet trước khi gọi API
- Fallback to cached data nếu API fail hoặc offline
- User không cần phải lo khi mất kết nối

### 3. Cached Endpoints
Những APIs được cache tự động:
- Schedule (học sinh, giáo viên)
- Grades (điểm số)
- Attendance (điểm danh)
- Assignments (bài tập)
- Classes, Subjects, Semesters
- News (tin tức)
- Notifications (thông báo)
- Parent children (danh sách con của phụ huynh)

## How It Works

### Architecture
```
┌─────────────────┐
│  UI Layer       │
└────────┬────────┘
         │
┌────────▼────────────────────┐
│  ApiService                 │
│  - _getWithCache()          │
│  - _getListWithCache()      │
└────────┬──────┬─────────────┘
         │      │
    ┌────▼──┐  ┌▼──────────────────┐
    │Online?│  │ConnectivityService│
    └────┬──┘  └──────────────────┘
         │
    ┌────▼──────────────────┐
    │ HTTP Request / Cache  │
    │ LocalStorageService   │
    └───────────────────────┘
```

### Code Example

**Get Schedule with Offline Support:**
```dart
// In api_service.dart
Future<List<ScheduleModel>> getScheduleByWeek(int userId) async {
  return _getListWithCache(
    "$baseUrl/schedule/user/$userId/week",
    "schedule_week_$userId",
    (item) => ScheduleModel.fromJson(item),
  );
}

// When user calls this:
// 1. Check if online
// 2. If online -> fetch from API -> cache -> return
// 3. If offline -> return cached data
```

## Cache Management

### Cache Keys
Cache keys follow pattern: `{feature}_{userId}_...`
- `schedule_week_123` - Schedule for user 123 for week
- `grades_456` - All grades for user 456
- `attendance_789` - Attendance records for user 789

### Manual Cache Operations
```dart
// Get storage service
final storage = LocalStorageService();

// Save data manually
await storage.save('my_key', myData);

// Get data
final data = storage.getRaw('my_key');

// Delete specific cache
await storage.delete('schedule_week_123');

// Clear all cache
await storage.clearAll();
```

## User Experience

### Scenario 1: Online Mode
1. User opens attendance screen
2. App fetches from API
3. Data cached locally
4. User sees fresh data

### Scenario 2: Offline Mode
1. User was online before, data cached
2. Network disconnected
3. User opens attendance screen
4. App shows cached data
5. User can still view information
6. No error, seamless experience

### Scenario 3: API Failure
1. User is online
2. API endpoint is down
3. App tries to fetch
4. Fallback to cached data automatically
5. Shows "Data may be outdated" indicator (optional)

## Technical Details

### Hive Implementation
- Box name: `fu_school_cache`
- Stores JSON strings for flexibility
- Non-blocking read/write operations
- Isolated from SharedPreferences

### Connectivity Implementation
- Real-time monitoring via `connectivity_plus`
- Handles WiFi, mobile data, no connection
- Graceful degradation

### Storage Service
- Singleton pattern for single instance
- Lazy initialization
- Error handling built-in

## Setup & Installation

1. **Packages already added to pubspec.yaml:**
   ```yaml
   hive: ^2.2.3
   hive_flutter: ^1.1.0
   connectivity_plus: ^5.0.0
   ```

2. **Initialize in main.dart:**
   ```dart
   void main() async {
     await Hive.initFlutter();
     runApp(const MaterialApp(...));
   }
   ```

3. **Services created:**
   - `lib/services/local_storage_service.dart`
   - `lib/services/connectivity_service.dart`

4. **ApiService enhanced with:**
   - `_getWithCache()` - For single object responses
   - `_getListWithCache()` - For list responses

## Testing Offline

### Method 1: Developer Mode
1. Enable `Airplane Mode` on device/emulator
2. Navigate through app - cached data will show

### Method 2: Network Throttling
1. Use Flutter DevTools
2. Simulate slow/no network
3. Verify fallback behavior

### Method 3: Manual Testing
1. Load data while online
2. Turn off WiFi/mobile
3. Close and reopen app
4. Data should still be visible

## Performance Benefits

1. **Faster Loading**: Cached data loads instantly
2. **Reduced Bandwidth**: Less data downloaded
3. **Better UX**: No loading spinners for cached request
4. **Network Independent**: Works without internet
5. **Server Relief**: Fewer repeated requests

## Future Enhancements

1. **Cache Expiration**: Invalidate cache after X hours
2. **Offline Indicator**: Badge showing "Offline" mode
3. **Selective Cache**: User chooses what to cache
4. **Sync on Reconnect**: Auto-refresh when back online
5. **Cache Size Management**: Limit total cache size

## Troubleshooting

**Issue: Cache not being cleared properly**
- Solution: Check `LocalStorageService.clearAll()` in logout flow

**Issue: Stale data showing**
- Solution: Add cache expiration timestamp checks

**Issue: Offline detection not working**
- Solution: Ensure `connectivity_plus` initialized before use

## Notes
- Login/Logout requests NOT cached (sensitive)
- Data modification (POST/PUT) updates cache immediately
- Cache survives app restart
- Android & iOS both supported
