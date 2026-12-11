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
	// class associated with syntax rule expression
	//

	[DataContract]
	public class	expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule expression
		{
			g_expression_1 = 1,	// non-assignment-expression

			g_expression_2 = 2,	// assignment

		};
		#endregion
		#region production markers associated with the syntax rule expression

		// markers associated with production: expression -> non-assignment-expression

		public enum production_marker_1 : ushort
		{
			m_non_assignment_expression,
			final
		};

		// markers associated with production: expression -> assignment

		public enum production_marker_2 : ushort
		{
			m_assignment,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule expression

		// Constructor declaration(s) associated with production(s) of syntax rule expression

		//
		// Constructor associated with the following production(s)
		// expression -> non-assignment-expression

		//

		public expression (non_assignment_expression p_non_assignment_expression) : base ((uint) ProductionID._expression_ID, (uint) production_kind.g_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_non_assignment_expression = p_non_assignment_expression;
		}

		//
		// Constructor associated with the following production(s)
		// expression -> assignment

		//

		public expression (assignment p_assignment) : base ((uint) ProductionID._expression_ID, (uint) production_kind.g_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_assignment = p_assignment;
		}

		public expression () { }

		// Copy constructor

		public expression (expression p_expression) : base (p_expression.id, p_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_expression.appInfo;
			switch ((production_kind) p_expression.kind)
			{
				case production_kind.g_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_non_assignment_expression = (p_expression.m_non_assignment_expression != null) ? new non_assignment_expression (p_expression.m_non_assignment_expression) : null) != null) m_non_assignment_expression.parent = this;
					break;
				case production_kind.g_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_assignment = (p_expression.m_assignment != null) ? new assignment (p_expression.m_assignment) : null) != null) m_assignment.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_non_assignment_expression?.Dispose ();
			m_assignment?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule expression

		// Content changing function(s) associated with production(s) of syntax rule expression

		//
		// Content changing function associated with following production(s)
		// expression -> non-assignment-expression

		//

		public void change(non_assignment_expression p_non_assignment_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_non_assignment_expression = p_non_assignment_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// expression -> assignment

		//

		public void change(assignment p_assignment)
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_assignment = p_assignment;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_non_assignment_expression != null) && m_non_assignment_expression.checkInclusion (element) ||
				(m_assignment != null) && m_assignment.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule expression

		//
		// emit production tree node associated with any production of syntax rule expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_expression_1:
					// emit syntax tree node associated with production
					// expression: non-assignment-expression

					s += m_non_assignment_expression.Emit (depth - 1);
				break;
				case production_kind.g_expression_2:
					// emit syntax tree node associated with production
					// expression: assignment

					s += m_assignment.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_expression_1:
					// emit syntax tree node associated with production
					// expression: non-assignment-expression

					s += m_non_assignment_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_expression_2:
					// emit syntax tree node associated with production
					// expression: assignment

					s += m_assignment.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			expression.production_kind kind = (expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case expression.production_kind.g_expression_1:
					// traverse syntax tree node associated with production
					// expression: non-assignment-expression

						m_non_assignment_expression.Visit (visitor, appData);
				break;
				case expression.production_kind.g_expression_2:
					// traverse syntax tree node associated with production
					// expression: assignment

						m_assignment.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_non_assignment_expression?.reparent (this);
			m_assignment?.reparent (this);
		}

		//
		// initialize object associated with syntax rule expression
		//

		public void _init ()
		{
			m_non_assignment_expression = null;
			m_assignment = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule expression

		// counter of all nodes associated with syntax rule expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule expression
		[DataMember (Name = "m_non_assignment_expression")] public non_assignment_expression m_non_assignment_expression { get; private set; }
		[DataMember (Name = "m_assignment")] public assignment m_assignment { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule expression

		// delegate function (callback) prototype associated with syntax rule expression
		public delegate bool expression_Callback (SyntaxTreeCallbackReason reason, expression.production_kind kind, expression p_expression);

		// event associated with syntax rule expression
		public event expression_Callback expression_Event;

		// event trigger associated with syntax rule expression
		public bool Raise_expression_Event (SyntaxTreeCallbackReason reason, expression.production_kind kind, expression p_expression)
		{
			bool? status = expression_Event?.Invoke (reason, kind, p_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule expression
		//
		// traverse syntax tree node associated with any production of syntax rule expression
		//

		public void Traverse (expression p_expression)
		{
			if (p_expression.isLocked())
				return;
			p_expression.dolock();
			expression.production_kind kind = (expression.production_kind) p_expression.kind;
			p_expression.turn_reset ();
			if (Raise_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_expression))
			switch (kind)
			{
				case expression.production_kind.g_expression_1:
					// traverse syntax tree node associated with production
					// expression: non-assignment-expression

					if (Raise_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression))
						Traverse (p_expression.m_non_assignment_expression);
					p_expression.turn_inc ();
					Raise_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression);
				break;
				case expression.production_kind.g_expression_2:
					// traverse syntax tree node associated with production
					// expression: assignment

					if (Raise_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression))
						Traverse (p_expression.m_assignment);
					p_expression.turn_inc ();
					Raise_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression);
				break;
			}
			Raise_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_expression);
			p_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule expression
		//

		public void TraverseCommon (expression p_expression)
		{
			expression.production_kind kind = (expression.production_kind) p_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_expression))
			switch (kind)
			{
				case expression.production_kind.g_expression_1:
					// traverse syntax tree node associated with production
					// expression: non-assignment-expression

						TraverseCommon (p_expression.m_non_assignment_expression);
				break;
				case expression.production_kind.g_expression_2:
					// traverse syntax tree node associated with production
					// expression: assignment

						TraverseCommon (p_expression.m_assignment);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule expression

		//
		// create syntax tree node associated with production
		// expression: non-assignment-expression

		//

		public expression expression_1 (non_assignment_expression p_non_assignment_expression)
		{
			expression p_expression_ref = new expression(p_non_assignment_expression);
			p_non_assignment_expression.parent = p_expression_ref;
			Raise_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression.production_kind.g_expression_1, p_expression_ref);
			return p_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// expression: assignment

		//

		public expression expression_2 (assignment p_assignment)
		{
			expression p_expression_ref = new expression(p_assignment);
			p_assignment.parent = p_expression_ref;
			Raise_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression.production_kind.g_expression_2, p_expression_ref);
			return p_expression_ref;
		}
		#endregion
	};
}
