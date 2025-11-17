import { useState, useEffect } from 'react';
import { ArrowLeft, Plus, X } from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { Department, EmploymentType, SalaryRange, UrgencyLevel } from '../../types';
import { getDepartments } from '../../services/departmentService';
import { personnelRequestService, CreatePersonnelRequestRequest } from '../../services/personnelRequestService';

interface CreatePersonnelRequestProps {
  onBack: () => void;
  onSuccess: () => void;
}

export default function CreatePersonnelRequest({ onBack, onSuccess }: CreatePersonnelRequestProps) {
  const { profile } = useAuth();
  const [loading, setLoading] = useState(false);
  const [departments, setDepartments] = useState<Department[]>([]);
  
  const [formData, setFormData] = useState<CreatePersonnelRequestRequest>({
    positionTitle: '',
    numberOfPositions: 1,
    employmentType: 'REGULAR',
    salaryRange: undefined,
    educationalRequirement: '',
    experienceRequired: '',
    skillsRequired: [''],
    jobPurpose: '',
    keyResponsibilities: [''],
    reportingTo: '',
    reasonForRequest: '',
    urgency: 'MEDIUM',
    expectedStartDate: undefined,
    budgetApproved: false,
    budgetCode: '',
    annualCost: undefined,
    departmentId: profile?.departmentId || '',
  });

  useEffect(() => {
    loadDepartments();
  }, []);

  const loadDepartments = async () => {
    try {
      const data = await getDepartments();
      setDepartments(data);
    } catch (error) {
      console.error('Error loading departments:', error);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    // Validate
    if (!formData.positionTitle || !formData.educationalRequirement || !formData.experienceRequired ||
        !formData.jobPurpose || !formData.reasonForRequest || !formData.departmentId) {
      alert('Please fill in all required fields');
      return;
    }

    const cleanedSkills = formData.skillsRequired.filter(s => s.trim() !== '');
    const cleanedResponsibilities = formData.keyResponsibilities.filter(r => r.trim() !== '');

    if (cleanedSkills.length === 0) {
      alert('Please add at least one required skill');
      return;
    }

    if (cleanedResponsibilities.length === 0) {
      alert('Please add at least one key responsibility');
      return;
    }

    setLoading(true);
    try {
      await personnelRequestService.create({
        ...formData,
        skillsRequired: cleanedSkills,
        keyResponsibilities: cleanedResponsibilities,
        salaryRange: formData.salaryRange || undefined,
        budgetCode: formData.budgetCode || undefined,
        annualCost: formData.annualCost || undefined,
        reportingTo: formData.reportingTo || undefined,
        expectedStartDate: formData.expectedStartDate || undefined,
      });
      alert('Personnel request created successfully');
      onSuccess();
    } catch (error: any) {
      alert(error.response?.data?.message || 'Failed to create personnel request');
    } finally {
      setLoading(false);
    }
  };

  const addSkill = () => {
    setFormData({ ...formData, skillsRequired: [...formData.skillsRequired, ''] });
  };

  const removeSkill = (index: number) => {
    const skills = formData.skillsRequired.filter((_, i) => i !== index);
    setFormData({ ...formData, skillsRequired: skills });
  };

  const updateSkill = (index: number, value: string) => {
    const skills = [...formData.skillsRequired];
    skills[index] = value;
    setFormData({ ...formData, skillsRequired: skills });
  };

  const addResponsibility = () => {
    setFormData({ ...formData, keyResponsibilities: [...formData.keyResponsibilities, ''] });
  };

  const removeResponsibility = (index: number) => {
    const responsibilities = formData.keyResponsibilities.filter((_, i) => i !== index);
    setFormData({ ...formData, keyResponsibilities: responsibilities });
  };

  const updateResponsibility = (index: number, value: string) => {
    const responsibilities = [...formData.keyResponsibilities];
    responsibilities[index] = value;
    setFormData({ ...formData, keyResponsibilities: responsibilities });
  };

  const employmentTypes: EmploymentType[] = ['REGULAR', 'CONTRACTUAL', 'PART_TIME', 'PROJECT_BASED', 'TEMPORARY', 'PROBATIONARY'];
  const salaryRanges: SalaryRange[] = ['ENTRY_LEVEL', 'JUNIOR', 'MID_LEVEL', 'SENIOR', 'MANAGERIAL', 'EXECUTIVE'];
  const urgencyLevels: UrgencyLevel[] = ['LOW', 'MEDIUM', 'HIGH', 'IMMEDIATE'];

  return (
    <div>
      <button
        onClick={onBack}
        className="inline-flex items-center gap-2 text-slate-600 hover:text-slate-900 mb-6"
      >
        <ArrowLeft size={20} />
        Back to List
      </button>

      <div className="bg-white rounded-xl border border-slate-200 p-6">
        <h2 className="text-2xl font-bold text-slate-900 mb-6">Create Personnel Request</h2>

        <form onSubmit={handleSubmit} className="space-y-8">
          {/* Position Details */}
          <div>
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Position Details</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Position Title <span className="text-red-500">*</span>
                </label>
                <input
                  type="text"
                  value={formData.positionTitle}
                  onChange={(e) => setFormData({ ...formData, positionTitle: e.target.value })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Number of Positions <span className="text-red-500">*</span>
                </label>
                <input
                  type="number"
                  min="1"
                  value={formData.numberOfPositions}
                  onChange={(e) => setFormData({ ...formData, numberOfPositions: parseInt(e.target.value) || 1 })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Employment Type <span className="text-red-500">*</span>
                </label>
                <select
                  value={formData.employmentType}
                  onChange={(e) => setFormData({ ...formData, employmentType: e.target.value })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                  required
                >
                  {employmentTypes.map((type) => (
                    <option key={type} value={type}>{type}</option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Salary Range</label>
                <select
                  value={formData.salaryRange || ''}
                  onChange={(e) => setFormData({ ...formData, salaryRange: e.target.value || undefined })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                >
                  <option value="">Select salary range</option>
                  {salaryRanges.map((range) => (
                    <option key={range} value={range}>{range}</option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Department <span className="text-red-500">*</span>
                </label>
                <select
                  value={formData.departmentId}
                  onChange={(e) => setFormData({ ...formData, departmentId: e.target.value })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                  required
                >
                  <option value="">Select department</option>
                  {departments.map((dept) => (
                    <option key={dept.id} value={dept.id}>{dept.department_name}</option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Reporting To</label>
                <input
                  type="text"
                  value={formData.reportingTo}
                  onChange={(e) => setFormData({ ...formData, reportingTo: e.target.value })}
                  placeholder="e.g., Department Head"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
            </div>
          </div>

          {/* Job Requirements */}
          <div>
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Job Requirements</h3>
            <div className="space-y-6">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Educational Requirement <span className="text-red-500">*</span>
                </label>
                <textarea
                  value={formData.educationalRequirement}
                  onChange={(e) => setFormData({ ...formData, educationalRequirement: e.target.value })}
                  rows={3}
                  placeholder="e.g., Bachelor's degree in Computer Science or related field"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Experience Required <span className="text-red-500">*</span>
                </label>
                <textarea
                  value={formData.experienceRequired}
                  onChange={(e) => setFormData({ ...formData, experienceRequired: e.target.value })}
                  rows={3}
                  placeholder="e.g., Minimum 3 years of relevant experience"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Required Skills <span className="text-red-500">*</span>
                </label>
                <div className="space-y-2">
                  {formData.skillsRequired.map((skill, index) => (
                    <div key={index} className="flex gap-2">
                      <input
                        type="text"
                        value={skill}
                        onChange={(e) => updateSkill(index, e.target.value)}
                        placeholder={`Skill ${index + 1}`}
                        className="flex-1 px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                      />
                      {formData.skillsRequired.length > 1 && (
                        <button
                          type="button"
                          onClick={() => removeSkill(index)}
                          className="px-3 py-2 border border-red-300 text-red-600 rounded-lg hover:bg-red-50"
                        >
                          <X size={20} />
                        </button>
                      )}
                    </div>
                  ))}
                  <button
                    type="button"
                    onClick={addSkill}
                    className="inline-flex items-center gap-2 px-4 py-2 text-slate-700 border border-slate-300 rounded-lg hover:bg-slate-50"
                  >
                    <Plus size={16} />
                    Add Skill
                  </button>
                </div>
              </div>
            </div>
          </div>

          {/* Job Description */}
          <div>
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Job Description</h3>
            <div className="space-y-6">
              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Job Purpose <span className="text-red-500">*</span>
                </label>
                <textarea
                  value={formData.jobPurpose}
                  onChange={(e) => setFormData({ ...formData, jobPurpose: e.target.value })}
                  rows={4}
                  placeholder="Describe the overall purpose and objectives of this position"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Key Responsibilities <span className="text-red-500">*</span>
                </label>
                <div className="space-y-2">
                  {formData.keyResponsibilities.map((responsibility, index) => (
                    <div key={index} className="flex gap-2">
                      <textarea
                        value={responsibility}
                        onChange={(e) => updateResponsibility(index, e.target.value)}
                        placeholder={`Responsibility ${index + 1}`}
                        rows={2}
                        className="flex-1 px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none"
                      />
                      {formData.keyResponsibilities.length > 1 && (
                        <button
                          type="button"
                          onClick={() => removeResponsibility(index)}
                          className="px-3 py-2 border border-red-300 text-red-600 rounded-lg hover:bg-red-50 self-start"
                        >
                          <X size={20} />
                        </button>
                      )}
                    </div>
                  ))}
                  <button
                    type="button"
                    onClick={addResponsibility}
                    className="inline-flex items-center gap-2 px-4 py-2 text-slate-700 border border-slate-300 rounded-lg hover:bg-slate-50"
                  >
                    <Plus size={16} />
                    Add Responsibility
                  </button>
                </div>
              </div>
            </div>
          </div>

          {/* Justification */}
          <div>
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Justification</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="md:col-span-2">
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Reason for Request <span className="text-red-500">*</span>
                </label>
                <textarea
                  value={formData.reasonForRequest}
                  onChange={(e) => setFormData({ ...formData, reasonForRequest: e.target.value })}
                  rows={4}
                  placeholder="Explain why this position is needed"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent resize-none"
                  required
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">
                  Urgency <span className="text-red-500">*</span>
                </label>
                <select
                  value={formData.urgency}
                  onChange={(e) => setFormData({ ...formData, urgency: e.target.value })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                  required
                >
                  {urgencyLevels.map((level) => (
                    <option key={level} value={level}>{level}</option>
                  ))}
                </select>
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Expected Start Date</label>
                <input
                  type="date"
                  value={formData.expectedStartDate || ''}
                  onChange={(e) => setFormData({ ...formData, expectedStartDate: e.target.value || undefined })}
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
            </div>
          </div>

          {/* Budget */}
          <div>
            <h3 className="text-lg font-semibold text-slate-900 mb-4">Budget Information</h3>
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <div className="md:col-span-2">
                <label className="inline-flex items-center gap-2 cursor-pointer">
                  <input
                    type="checkbox"
                    checked={formData.budgetApproved}
                    onChange={(e) => setFormData({ ...formData, budgetApproved: e.target.checked })}
                    className="w-5 h-5 text-slate-900 rounded focus:ring-2 focus:ring-slate-900"
                  />
                  <span className="text-sm font-medium text-slate-700">Budget Approved</span>
                </label>
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Budget Code</label>
                <input
                  type="text"
                  value={formData.budgetCode}
                  onChange={(e) => setFormData({ ...formData, budgetCode: e.target.value })}
                  placeholder="e.g., HR-2024-001"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>

              <div>
                <label className="block text-sm font-medium text-slate-700 mb-2">Annual Cost (PHP)</label>
                <input
                  type="number"
                  min="0"
                  step="0.01"
                  value={formData.annualCost || ''}
                  onChange={(e) => setFormData({ ...formData, annualCost: parseFloat(e.target.value) || undefined })}
                  placeholder="0.00"
                  className="w-full px-4 py-2 border border-slate-300 rounded-lg focus:ring-2 focus:ring-slate-900 focus:border-transparent"
                />
              </div>
            </div>
          </div>

          {/* Action Buttons */}
          <div className="flex gap-4 pt-6 border-t border-slate-200">
            <button
              type="button"
              onClick={onBack}
              className="px-6 py-2 border border-slate-300 text-slate-700 rounded-lg hover:bg-slate-50 transition-colors"
            >
              Cancel
            </button>
            <button
              type="submit"
              disabled={loading}
              className="flex-1 px-6 py-2 bg-slate-900 text-white rounded-lg hover:bg-slate-800 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
            >
              {loading ? 'Creating...' : 'Create Personnel Request'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
