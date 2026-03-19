class NewsModel {
  final int newsId;
  final String title;
  final String content;
  final String publishDate;

  NewsModel({
    required this.newsId,
    required this.title,
    required this.content,
    required this.publishDate,
  });

  factory NewsModel.fromJson(Map<String, dynamic> json) {
    return NewsModel(
      newsId: json['newsId'],
      title: json['title'],
      content: json['content'],
      publishDate: json['publishDate'],
    );
  }
}
