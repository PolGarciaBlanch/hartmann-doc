import 'package:flutter/material.dart';

class TriageResultScreen extends StatelessWidget {
  final String symptomsDescription;
  final Color resultColor;
  final String idDocument;
  final String fullName;
  final String dateOfBirth;
  const TriageResultScreen({
    super.key,
    required this.symptomsDescription,
    required this.resultColor,
    required this.idDocument,
    required this.fullName,
    required this.dateOfBirth,
  });

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: resultColor,
      appBar: AppBar(
        backgroundColor: const Color(0xFFFFF3CD),
        elevation: 0,
        centerTitle: true,
        title: const Text(
          'Hartmann Doc',
          style: TextStyle(
            color: Colors.teal,
            fontWeight: FontWeight.bold,
            fontSize: 22,
          ),
        ),
        iconTheme: const IconThemeData(color: Colors.teal),
      ),
      body: Padding(
        padding: const EdgeInsets.all(16.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Container(
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: resultColor,
                borderRadius: BorderRadius.circular(10),
              ),
              child: Text(
                _urgencyLevelText(resultColor),
                style: const TextStyle(
                  fontWeight: FontWeight.bold,
                  fontSize: 18,
                  color: Colors.black,
                ),
                textAlign: TextAlign.center,
              ),
            ),
            const SizedBox(height: 18),
            Container(
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: Colors.white,
                borderRadius: BorderRadius.circular(10),
                border: Border.all(color: Colors.black12),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Text(
                    'Patient Details',
                    style: TextStyle(fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 8),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Text('Name:  $fullName'),
                      Text('ID Document: $idDocument'),
                    ],
                  ),
                  const SizedBox(height: 8),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [Text('Date of Birth: $dateOfBirth')],
                  ),
                  const SizedBox(height: 8),
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [Text('Atention ID: HD-923012')],
                  ),
                ],
              ),
            ),
            const SizedBox(height: 18),
            Container(
              padding: const EdgeInsets.all(12),
              decoration: BoxDecoration(
                color: Colors.white,
                borderRadius: BorderRadius.circular(10),
                border: Border.all(color: Colors.black12),
              ),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Text(
                    'Your Condition',
                    style: TextStyle(fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 8),
                  Text('Symptoms: $symptomsDescription'),
                  // Add AI summary if available
                ],
              ),
            ),
            const Spacer(),
            const SizedBox(height: 8),
            const Text(
              'Estimated waiting time: 25-35 min.\nWe will notify you when your turn is near. Geofencing Activated.',
              style: TextStyle(fontSize: 12, color: Colors.grey),
              textAlign: TextAlign.center,
            ),
          ],
        ),
      ),
    );
  }

  String _urgencyLevelText(Color color) {
    if (color == Colors.yellow[700]) {
      return 'URGENCY: YELLOW LEVEL';
    } else if (color == Colors.orange) {
      return 'URGENCY: ORANGE LEVEL';
    } else if (color == Colors.red) {
      return 'URGENCY: RED LEVEL';
    } else {
      return 'URGENCY';
    }
  }
}
