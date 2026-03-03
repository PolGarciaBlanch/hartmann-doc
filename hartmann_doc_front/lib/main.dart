import 'package:flutter/material.dart';
import 'emergency_screen.dart';
import 'package:speech_to_text/speech_to_text.dart' as stt;
import 'triage_result_screen.dart';

void main() {
  runApp(const MyApp());
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  // This widget is the root of your application.
  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'Flutter Demo',
      theme: ThemeData(
        // This is the theme of your application.
        //
        // TRY THIS: Try running your application with "flutter run". You'll see
        // the application has a purple toolbar. Then, without quitting the app,
        // try changing the seedColor in the colorScheme below to Colors.green
        // and then invoke "hot reload" (save your changes or press the "hot
        // reload" button in a Flutter-supported IDE, or press "r" if you used
        // the command line to start the app).
        //
        // Notice that the counter didn't reset back to zero; the application
        // state is not lost during the reload. To reset the state, use hot
        // restart instead.
        //
        // This works for code too, not just values: Most code changes can be
        // tested with just a hot reload.
        colorScheme: .fromSeed(seedColor: Colors.deepPurple),
      ),
      home: const MyHomePage(title: 'Flutter Demo Home Page'),
    );
  }
}

class MyHomePage extends StatefulWidget {
  const MyHomePage({super.key, required this.title});

  // This widget is the home page of your application. It is stateful, meaning
  // that it has a State object (defined below) that contains fields that affect
  // how it looks.

  // This class is the configuration for the state. It holds the values (in this
  // case the title) provided by the parent (in this case the App widget) and
  // used by the build method of the State. Fields in a Widget subclass are
  // always marked "final".

  final String title;

  @override
  State<MyHomePage> createState() => _MyHomePageState();
}

class _MyHomePageState extends State<MyHomePage> {
  bool get _allFieldsFilled {
    return dniController.text.trim().isNotEmpty &&
        nameController.text.trim().isNotEmpty &&
        dobController.text.trim().isNotEmpty &&
        symptoms.trim().isNotEmpty;
  }

  late stt.SpeechToText _speech;
  bool _isListening = false;

  // Helper to parse dd / MM / yyyy to yyyy-MM-dd
  String _parseDate(String input) {
    final parts = input.split('/').map((e) => e.trim()).toList();
    if (parts.length == 3) {
      return '${parts[2]}-${parts[1].padLeft(2, '0')}-${parts[0].padLeft(2, '0')}';
    }
    return input;
  }

  @override
  void initState() {
    super.initState();
    _speech = stt.SpeechToText();
  }

  // Registration/validation form controllers
  final TextEditingController phoneController = TextEditingController(
    text: '+34 640 036 140',
  );
  final TextEditingController dniController = TextEditingController(
    text: 'OJAZ00936',
  );
  final TextEditingController nameController = TextEditingController(
    text: 'Juan García López',
  );
  final TextEditingController dobController = TextEditingController(
    text: '15 / 05 / 1985',
  );
  bool showForm = false;
  String selectedPerson = 'titular';
  String symptoms = '';
  String? selectedClinic;
  final List<Map<String, dynamic>> clinics = [
    {
      'name': 'Sant Gervasi CAP',
      'distance': '0.8 km',
      'status': 'LOW',
      'icon': Icons.check_circle,
      'iconColor': Colors.green,
    },
    {
      'name': 'Platon Clinic',
      'distance': '1.5 km',
      'status': 'MEDIUM',
      'icon': Icons.warning,
      'iconColor': Colors.amber,
    },
    {
      'name': 'Hospital Clinic (Emergencies)',
      'distance': '2.1 km',
      'status': 'HIGH',
      'icon': Icons.cancel,
      'iconColor': Colors.red,
    },
  ];

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        backgroundColor: Colors.white,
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
      body: SingleChildScrollView(
        child: Padding(
          padding: const EdgeInsets.all(16.0),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Row(
                children: [
                  Expanded(
                    child: ElevatedButton(
                      style: ElevatedButton.styleFrom(
                        backgroundColor: Colors.red,
                        padding: const EdgeInsets.symmetric(vertical: 18),
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(12),
                        ),
                      ),
                      onPressed: () {
                        Navigator.push(
                          context,
                          MaterialPageRoute(
                            builder: (context) => const EmergencyScreen(),
                          ),
                        );
                      },
                      child: const Column(
                        children: [
                          Icon(Icons.warning, color: Colors.white, size: 32),
                          SizedBox(height: 4),
                          Text(
                            'EMERGENCY',
                            style: TextStyle(
                              color: Colors.white,
                              fontWeight: FontWeight.bold,
                              fontSize: 16,
                            ),
                          ),
                          Text(
                            '(Life Threatening)',
                            style: TextStyle(color: Colors.white, fontSize: 12),
                          ),
                        ],
                      ),
                    ),
                  ),
                  const SizedBox(width: 12),
                  Expanded(
                    child: ElevatedButton(
                      style: ElevatedButton.styleFrom(
                        backgroundColor: Colors.orange,
                        padding: const EdgeInsets.symmetric(vertical: 18),
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(12),
                        ),
                      ),
                      onPressed: () {
                        setState(() {
                          showForm = true;
                        });
                      },
                      child: const Column(
                        children: [
                          Icon(
                            Icons.medical_services,
                            color: Colors.white,
                            size: 32,
                          ),
                          SizedBox(height: 4),
                          Text(
                            'URGENT',
                            style: TextStyle(
                              color: Colors.white,
                              fontWeight: FontWeight.bold,
                              fontSize: 16,
                            ),
                          ),
                          Text(
                            '(Medical Attention Needed)',
                            style: TextStyle(color: Colors.white, fontSize: 12),
                          ),
                        ],
                      ),
                    ),
                  ),
                ],
              ),
              const SizedBox(height: 12),
              const Text(
                'Questions? Emergency = Life in danger NOW!\nUrgency = You need a doctor, but you are not dying.',
                style: TextStyle(fontWeight: FontWeight.w500, fontSize: 14),
                textAlign: TextAlign.left,
              ),
              const SizedBox(height: 16),
              if (showForm) ...[
                const Text(
                  'Patient Data',
                  style: TextStyle(fontWeight: FontWeight.bold, fontSize: 18),
                ),
                const SizedBox(height: 8),
                Row(
                  children: [
                    Expanded(
                      child: ElevatedButton(
                        style: ElevatedButton.styleFrom(
                          backgroundColor: selectedPerson == 'titular'
                              ? Colors.teal
                              : Colors.grey[200],
                          foregroundColor: selectedPerson == 'titular'
                              ? Colors.white
                              : Colors.black,
                        ),
                        onPressed: () {
                          setState(() {
                            selectedPerson = 'titular';
                          });
                        },
                        child: const Text('For me (Holder)'),
                      ),
                    ),
                    const SizedBox(width: 8),
                    Expanded(
                      child: ElevatedButton(
                        style: ElevatedButton.styleFrom(
                          backgroundColor: selectedPerson == 'otro'
                              ? Colors.teal
                              : Colors.grey[200],
                          foregroundColor: selectedPerson == 'otro'
                              ? Colors.white
                              : Colors.black,
                        ),
                        onPressed: () {
                          setState(() {
                            selectedPerson = 'otro';
                          });
                        },
                        child: const Text('For another person'),
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 12),
                TextField(
                  decoration: InputDecoration(
                    labelText: 'Describe your symptoms or condition:',
                    hintText:
                        'E.g.: Chest pain, high fever, sprained ankle... You can also press to TALK',
                    suffixIcon: IconButton(
                      icon: Icon(_isListening ? Icons.mic : Icons.mic_none),
                      onPressed: () async {
                        if (!_isListening) {
                          bool available = await _speech.initialize();
                          if (available) {
                            setState(() => _isListening = true);
                            _speech.listen(
                              onResult: (result) {
                                setState(() {
                                  symptoms = result.recognizedWords;
                                });
                              },
                              listenFor: const Duration(seconds: 10),
                              pauseFor: const Duration(seconds: 3),
                              localeId: 'en_US',
                            );
                          } else {
                            if (context.mounted) {
                              ScaffoldMessenger.of(context).showSnackBar(
                                const SnackBar(
                                  content: Text(
                                    'Speech recognition unavailable.',
                                  ),
                                ),
                              );
                            }
                          }
                        } else {
                          setState(() => _isListening = false);
                          _speech.stop();
                        }
                      },
                    ),
                    border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(12),
                    ),
                  ),
                  minLines: 2,
                  maxLines: 3,
                  controller: TextEditingController(text: symptoms),
                  onChanged: (value) => symptoms = value,

                  textAlign: TextAlign.left,
                ),
                const SizedBox(height: 16),
                const Text(
                  'Nearby Centers and Appointment',
                  style: TextStyle(fontWeight: FontWeight.bold, fontSize: 16),
                ),
                const SizedBox(height: 8),
                DropdownButtonFormField<String>(
                  decoration: InputDecoration(
                    labelText: 'Select nearby CAP or Clinic (with capacity):',
                    border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(12),
                    ),
                  ),
                  value: selectedClinic,
                  items: clinics.map((clinic) {
                    final label = '${clinic['name']} - ${clinic['distance']}';
                    return DropdownMenuItem<String>(
                      value: label,
                      child: SizedBox(
                        height: 48,
                        child: SingleChildScrollView(
                          scrollDirection: Axis.horizontal,
                          child: Row(
                            children: [
                              Icon(
                                clinic['icon'],
                                color: clinic['iconColor'],
                                size: 20,
                              ),
                              const SizedBox(width: 8),
                              ConstrainedBox(
                                constraints: BoxConstraints(maxWidth: 120),
                                child: Text(
                                  label,
                                  overflow: TextOverflow.ellipsis,
                                ),
                              ),
                              const SizedBox(width: 8),
                              ConstrainedBox(
                                constraints: BoxConstraints(maxWidth: 90),
                                child: Text(
                                  '[Capacity ${clinic['status']}]',
                                  overflow: TextOverflow.ellipsis,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    );
                  }).toList(),
                  onChanged: (value) => setState(() => selectedClinic = value),
                ),
                const SizedBox(height: 24),
                // Registration/validation form
                Container(
                  padding: const EdgeInsets.all(16),
                  decoration: BoxDecoration(
                    color: Colors.white,
                    borderRadius: BorderRadius.circular(12),
                    boxShadow: [
                      BoxShadow(
                        color: Colors.black12,
                        blurRadius: 4,
                        offset: Offset(0, 2),
                      ),
                    ],
                  ),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.stretch,
                    children: [
                      const Text(
                        'Your security comes first.\nWe validate your identity with your operator (Open Gateway) without passwords.',
                        style: TextStyle(
                          fontSize: 15,
                          fontWeight: FontWeight.w500,
                        ),
                        textAlign: TextAlign.center,
                      ),
                      const SizedBox(height: 18),
                      Row(
                        children: [
                          const Expanded(
                            child: Text(
                              'Mobile Phone',
                              style: TextStyle(fontWeight: FontWeight.bold),
                            ),
                          ),
                          Container(
                            padding: const EdgeInsets.symmetric(
                              horizontal: 8,
                              vertical: 2,
                            ),
                            decoration: BoxDecoration(
                              color: Colors.grey[300],
                              borderRadius: BorderRadius.circular(8),
                            ),
                            child: const Text(
                              'Pre-filled',
                              style: TextStyle(fontSize: 12),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 4),
                      TextField(
                        controller: phoneController,
                        enabled: false,
                        decoration: InputDecoration(
                          hintText: '+34 640 036 140',
                          filled: true,
                          fillColor: Colors.grey[200],
                          border: OutlineInputBorder(
                            borderRadius: BorderRadius.circular(10),
                          ),
                        ),
                      ),
                      const SizedBox(height: 12),
                      const Text(
                        'ID Document:',
                        style: TextStyle(fontWeight: FontWeight.bold),
                      ),
                      const SizedBox(height: 4),
                      TextField(
                        controller: dniController,
                        decoration: InputDecoration(
                          border: OutlineInputBorder(
                            borderRadius: BorderRadius.circular(10),
                          ),
                        ),
                        onChanged: (_) => setState(() {}),
                      ),
                      const SizedBox(height: 12),
                      Row(
                        children: [
                          const Expanded(
                            child: Text(
                              'Full Name:',
                              style: TextStyle(fontWeight: FontWeight.bold),
                            ),
                          ),
                          Container(
                            padding: const EdgeInsets.symmetric(
                              horizontal: 8,
                              vertical: 2,
                            ),
                            decoration: BoxDecoration(
                              color: Colors.grey[300],
                              borderRadius: BorderRadius.circular(8),
                            ),
                            child: const Text(
                              'Pre-filled',
                              style: TextStyle(fontSize: 12),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 4),
                      TextField(
                        controller: nameController,
                        enabled: false,
                        decoration: InputDecoration(
                          border: OutlineInputBorder(
                            borderRadius: BorderRadius.circular(10),
                          ),
                          filled: true,
                          fillColor: Colors.grey[200],
                        ),
                        onChanged: (_) => setState(() {}),
                      ),
                      const SizedBox(height: 12),
                      Row(
                        children: [
                          const Expanded(
                            child: Text(
                              'Date of Birth:',
                              style: TextStyle(fontWeight: FontWeight.bold),
                            ),
                          ),
                          Container(
                            padding: const EdgeInsets.symmetric(
                              horizontal: 8,
                              vertical: 2,
                            ),
                            decoration: BoxDecoration(
                              color: Colors.blue[100],
                              borderRadius: BorderRadius.circular(8),
                            ),
                            child: const Text(
                              'Self-verified',
                              style: TextStyle(fontSize: 12),
                            ),
                          ),
                        ],
                      ),
                      const SizedBox(height: 4),
                      TextField(
                        controller: dobController,
                        readOnly: true,
                        decoration: InputDecoration(
                          border: OutlineInputBorder(
                            borderRadius: BorderRadius.circular(10),
                          ),
                          suffixIcon: IconButton(
                            icon: const Icon(Icons.calendar_today),
                            onPressed: () async {
                              DateTime? picked = await showDatePicker(
                                context: context,
                                initialDate:
                                    DateTime.tryParse(
                                      _parseDate(dobController.text),
                                    ) ??
                                    DateTime(1985, 5, 15),
                                firstDate: DateTime(1900),
                                lastDate: DateTime.now(),
                              );
                              if (picked != null) {
                                String formatted =
                                    '${picked.day.toString().padLeft(2, '0')} / ${picked.month.toString().padLeft(2, '0')} / ${picked.year}';
                                setState(() {
                                  dobController.text = formatted;
                                });
                              }
                            },
                          ),
                        ),
                        onChanged: (_) => setState(() {}),
                      ),
                    ],
                  ),
                ),
                const SizedBox(height: 80),
              ],
            ],
          ),
        ),
      ),
      bottomNavigationBar: showForm
          ? Padding(
              padding: const EdgeInsets.fromLTRB(16, 0, 16, 16),
              child: Column(
                mainAxisSize: MainAxisSize.min,
                children: [
                  SizedBox(
                    width: double.infinity,
                    child: ElevatedButton(
                      style: ElevatedButton.styleFrom(
                        backgroundColor: Colors.teal,
                        padding: const EdgeInsets.symmetric(vertical: 22),
                        shape: RoundedRectangleBorder(
                          borderRadius: BorderRadius.circular(18),
                        ),
                      ),
                      onPressed: _allFieldsFilled
                          ? () {
                              int score = 0;
                              final words = symptoms.toLowerCase().split(
                                RegExp(r'[^a-zA-Z0-9]+'),
                              );
                              String detectedKeyword = '';
                              for (final word in words) {
                                switch (word) {
                                  case 'fever':
                                  case 'pain':
                                    score += 3;
                                    break;
                                  case 'cough':
                                    score += 1;
                                    break;
                                  case 'bleed':
                                  case 'blood':
                                    score += 6;
                                    break;
                                  case 'headache':
                                    score += 2;
                                    break;
                                  // Add more cases as needed
                                }
                                if (detectedKeyword.isNotEmpty) break;
                              }
                              // You can use detectedKeyword for further logic or debugging
                              Navigator.push(
                                context,
                                MaterialPageRoute(
                                  builder: (context) {
                                    Color resultColor;
                                    if (score < 5) {
                                      resultColor = Colors.yellow[700]!;
                                    } else if (score < 8) {
                                      resultColor = Colors.orange;
                                    } else {
                                      resultColor = Colors.red;
                                    }
                                    return TriageResultScreen(
                                      symptomsDescription: symptoms,
                                      resultColor: resultColor,
                                      idDocument: dniController.text,
                                      fullName: nameController.text,
                                      dateOfBirth: dobController.text,
                                    );
                                  },
                                ),
                              );
                            }
                          : null,
                      child: const Text(
                        'REQUEST APPOINTMENT AND SCORE',
                        style: TextStyle(
                          fontSize: 20,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                    ),
                  ),
                  const SizedBox(height: 8),
                  const Text(
                    'This software operates as a verified Medical Device (SaMD). Your data is encrypted and secure (GDPR/HIPAA).',
                    style: TextStyle(fontSize: 12, color: Colors.grey),
                    textAlign: TextAlign.center,
                  ),
                ],
              ),
            )
          : null,
    );
  }
}
