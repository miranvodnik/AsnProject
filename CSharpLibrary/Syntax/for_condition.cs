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
	// class associated with syntax rule for-condition
	//

	[DataContract]
	public class	for_condition : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule for-condition
		public enum production_kind : ushort	// enumerated production(s) of syntax rule for-condition
		{
			g_for_condition_1 = 1,	// boolean-expression

		};
		#endregion
		#region production markers associated with the syntax rule for-condition

		// markers associated with production: for-condition -> boolean-expression

		public enum production_marker_1 : ushort
		{
			m_boolean_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule for-condition

		// Constructor declaration(s) associated with production(s) of syntax rule for-condition

		//
		// Constructor associated with the following production(s)
		// for-condition -> boolean-expression

		//

		public for_condition (boolean_expression p_boolean_expression) : base ((uint) ProductionID._for_condition_ID, (uint) production_kind.g_for_condition_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_boolean_expression = p_boolean_expression;
		}

		public for_condition () { }

		// Copy constructor

		public for_condition (for_condition p_for_condition) : base (p_for_condition.id, p_for_condition.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_for_condition.appInfo;
			switch ((production_kind) p_for_condition.kind)
			{
				case production_kind.g_for_condition_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_boolean_expression = (p_for_condition.m_boolean_expression != null) ? new boolean_expression (p_for_condition.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "for_condition" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new for_condition (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_boolean_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule for-condition

		// Content changing function(s) associated with production(s) of syntax rule for-condition

		//
		// Content changing function associated with following production(s)
		// for-condition -> boolean-expression

		//

		public void change(boolean_expression p_boolean_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_for_condition_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_boolean_expression = p_boolean_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule for-condition
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_boolean_expression != null) && m_boolean_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule for-condition

		//
		// emit production tree node associated with any production of syntax rule for-condition
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_for_condition_1:
					// emit syntax tree node associated with production
					// for-condition: boolean-expression

					s += m_boolean_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule for-condition
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "for_condition (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_for_condition_1:
					// emit syntax tree node associated with production
					// for-condition: boolean-expression

					s += m_boolean_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule for-condition

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule for-condition with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			for_condition.production_kind kind = (for_condition.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case for_condition.production_kind.g_for_condition_1:
					// traverse syntax tree node associated with production
					// for-condition: boolean-expression

						m_boolean_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_boolean_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule for-condition
		//

		public void _init ()
		{
			m_boolean_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule for-condition

		// counter of all nodes associated with syntax rule for-condition
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule for-condition
		[DataMember (Name = "m_boolean_expression")] public boolean_expression m_boolean_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule for-condition

		// delegate function (callback) prototype associated with syntax rule for-condition
		public delegate bool for_condition_Callback (SyntaxTreeCallbackReason reason, for_condition.production_kind kind, for_condition p_for_condition);

		// event associated with syntax rule for-condition
		public event for_condition_Callback for_condition_Event;

		// event trigger associated with syntax rule for-condition
		public bool Raise_for_condition_Event (SyntaxTreeCallbackReason reason, for_condition.production_kind kind, for_condition p_for_condition)
		{
			bool? status = for_condition_Event?.Invoke (reason, kind, p_for_condition);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule for-condition
		//
		// traverse syntax tree node associated with any production of syntax rule for-condition
		//

		public void Traverse (for_condition p_for_condition)
		{
			if (p_for_condition.isLocked())
				return;
			p_for_condition.dolock();
			for_condition.production_kind kind = (for_condition.production_kind) p_for_condition.kind;
			p_for_condition.turn_reset ();
			if (Raise_for_condition_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_for_condition))
			switch (kind)
			{
				case for_condition.production_kind.g_for_condition_1:
					// traverse syntax tree node associated with production
					// for-condition: boolean-expression

					if (Raise_for_condition_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_condition))
						Traverse (p_for_condition.m_boolean_expression);
					p_for_condition.turn_inc ();
					Raise_for_condition_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_condition);
				break;
			}
			Raise_for_condition_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_for_condition);
			p_for_condition.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule for-condition
		//

		public void TraverseCommon (for_condition p_for_condition)
		{
			for_condition.production_kind kind = (for_condition.production_kind) p_for_condition.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_for_condition))
			switch (kind)
			{
				case for_condition.production_kind.g_for_condition_1:
					// traverse syntax tree node associated with production
					// for-condition: boolean-expression

						TraverseCommon (p_for_condition.m_boolean_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_for_condition);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule for-condition

		//
		// create syntax tree node associated with production
		// for-condition: boolean-expression

		//

		public for_condition for_condition_1 (boolean_expression p_boolean_expression)
		{
			for_condition p_for_condition_ref = new for_condition(p_boolean_expression);
			p_boolean_expression.parent = p_for_condition_ref;
			Raise_for_condition_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_condition.production_kind.g_for_condition_1, p_for_condition_ref);
			return p_for_condition_ref;
		}
		#endregion
	};
}
