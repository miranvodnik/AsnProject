//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule right-shift-assignment
	//

	[DataContract]
	public class	right_shift_assignment : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule right-shift-assignment
		public enum production_kind : ushort	// enumerated production(s) of syntax rule right-shift-assignment
		{
			g_right_shift_assignment_1 = 1,	// '>' '>' '='

		};
		#endregion
		#region production markers associated with the syntax rule right-shift-assignment

		// markers associated with production: right-shift-assignment -> '>' '>' '='

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule right-shift-assignment

		// Constructor declaration(s) associated with production(s) of syntax rule right-shift-assignment

		//
		// Constructor associated with the following production(s)
		// right-shift-assignment -> '>' '>' '='

		//

		public right_shift_assignment (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._right_shift_assignment_ID, (uint) production_kind.g_right_shift_assignment_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_gt_op = p_token;
			children[1] = m_gt_op_1 = p_token_1;
			children[2] = m_equ_op = p_token_2;
		}

		public right_shift_assignment () { }

		// Copy constructor

		public right_shift_assignment (right_shift_assignment p_right_shift_assignment) : base (p_right_shift_assignment.id, p_right_shift_assignment.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_right_shift_assignment.appInfo;
			switch ((production_kind) p_right_shift_assignment.kind)
			{
				case production_kind.g_right_shift_assignment_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_gt_op = (p_right_shift_assignment.m_gt_op != null) ? new SyntaxTreeToken (p_right_shift_assignment.m_gt_op) : null) != null) m_gt_op.parent = this;
					if ((children [1] = m_gt_op_1 = (p_right_shift_assignment.m_gt_op_1 != null) ? new SyntaxTreeToken (p_right_shift_assignment.m_gt_op_1) : null) != null) m_gt_op_1.parent = this;
					if ((children [2] = m_equ_op = (p_right_shift_assignment.m_equ_op != null) ? new SyntaxTreeToken (p_right_shift_assignment.m_equ_op) : null) != null) m_equ_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "right_shift_assignment" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new right_shift_assignment (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_gt_op?.Dispose ();
			m_gt_op_1?.Dispose ();
			m_equ_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule right-shift-assignment

		// Content changing function(s) associated with production(s) of syntax rule right-shift-assignment

		//
		// Content changing function associated with following production(s)
		// right-shift-assignment -> '>' '>' '='

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_right_shift_assignment_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_gt_op = p_token;
			children [1] = m_gt_op_1 = p_token_1;
			children [2] = m_equ_op = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule right-shift-assignment
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				(m_gt_op_1 != null) && m_gt_op_1.checkInclusion (element) ||
				(m_equ_op != null) && m_equ_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule right-shift-assignment

		//
		// emit production tree node associated with any production of syntax rule right-shift-assignment
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_right_shift_assignment_1:
					// emit syntax tree node associated with production
					// right-shift-assignment: '>' '>' '='

					s += m_gt_op.Emit (depth - 1);
					s += " ";
					s += m_gt_op_1.Emit (depth - 1);
					s += " ";
					s += m_equ_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule right-shift-assignment
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "right_shift_assignment (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_right_shift_assignment_1:
					// emit syntax tree node associated with production
					// right-shift-assignment: '>' '>' '='

					s += "gt_op";
					s += ' ';
					s += "gt_op";
					s += ' ';
					s += "equ_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule right-shift-assignment

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule right-shift-assignment with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			right_shift_assignment.production_kind kind = (right_shift_assignment.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case right_shift_assignment.production_kind.g_right_shift_assignment_1:
					// traverse syntax tree node associated with production
					// right-shift-assignment: '>' '>' '='

						m_gt_op.Visit (visitor, appData);
						m_gt_op_1.Visit (visitor, appData);
						m_equ_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_gt_op?.reparent (this);
			m_gt_op_1?.reparent (this);

			m_equ_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule right-shift-assignment
		//

		public void _init ()
		{
			m_gt_op = null;
			m_gt_op_1 = null;
			m_equ_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule right-shift-assignment

		// counter of all nodes associated with syntax rule right-shift-assignment
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule right-shift-assignment
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		[DataMember (Name = "m_gt_op_1")] public SyntaxTreeToken m_gt_op_1 { get; private set; }
		[DataMember (Name = "m_equ_op")] public SyntaxTreeToken m_equ_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule right-shift-assignment

		// delegate function (callback) prototype associated with syntax rule right-shift-assignment
		public delegate bool right_shift_assignment_Callback (SyntaxTreeCallbackReason reason, right_shift_assignment.production_kind kind, right_shift_assignment p_right_shift_assignment);

		// event associated with syntax rule right-shift-assignment
		public event right_shift_assignment_Callback right_shift_assignment_Event;

		// event trigger associated with syntax rule right-shift-assignment
		public bool Raise_right_shift_assignment_Event (SyntaxTreeCallbackReason reason, right_shift_assignment.production_kind kind, right_shift_assignment p_right_shift_assignment)
		{
			bool? status = right_shift_assignment_Event?.Invoke (reason, kind, p_right_shift_assignment);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule right-shift-assignment
		//
		// traverse syntax tree node associated with any production of syntax rule right-shift-assignment
		//

		public void Traverse (right_shift_assignment p_right_shift_assignment)
		{
			if (p_right_shift_assignment.isLocked())
				return;
			p_right_shift_assignment.dolock();
			right_shift_assignment.production_kind kind = (right_shift_assignment.production_kind) p_right_shift_assignment.kind;
			p_right_shift_assignment.turn_reset ();
			if (Raise_right_shift_assignment_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_right_shift_assignment))
			switch (kind)
			{
				case right_shift_assignment.production_kind.g_right_shift_assignment_1:
					// traverse syntax tree node associated with production
					// right-shift-assignment: '>' '>' '='

				break;
			}
			Raise_right_shift_assignment_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_right_shift_assignment);
			p_right_shift_assignment.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule right-shift-assignment
		//

		public void TraverseCommon (right_shift_assignment p_right_shift_assignment)
		{
			right_shift_assignment.production_kind kind = (right_shift_assignment.production_kind) p_right_shift_assignment.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_right_shift_assignment))
			switch (kind)
			{
				case right_shift_assignment.production_kind.g_right_shift_assignment_1:
					// traverse syntax tree node associated with production
					// right-shift-assignment: '>' '>' '='

						TraverseCommon (p_right_shift_assignment.m_gt_op);
						TraverseCommon (p_right_shift_assignment.m_gt_op_1);
						TraverseCommon (p_right_shift_assignment.m_equ_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_right_shift_assignment);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule right-shift-assignment

		//
		// create syntax tree node associated with production
		// right-shift-assignment: '>' '>' '='

		//

		public right_shift_assignment right_shift_assignment_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			right_shift_assignment p_right_shift_assignment_ref = new right_shift_assignment(p_token, p_token_1, p_token_2);
			p_token.parent = p_right_shift_assignment_ref;
			p_token_1.parent = p_right_shift_assignment_ref;
			p_token_2.parent = p_right_shift_assignment_ref;
			Raise_right_shift_assignment_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, right_shift_assignment.production_kind.g_right_shift_assignment_1, p_right_shift_assignment_ref);
			return p_right_shift_assignment_ref;
		}
		#endregion
	};
}
