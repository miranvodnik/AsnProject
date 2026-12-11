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
	// class associated with syntax rule variable-reference
	//

	[DataContract]
	public class	variable_reference : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variable-reference
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variable-reference
		{
			g_variable_reference_1 = 1,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule variable-reference

		// markers associated with production: variable-reference -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variable-reference

		// Constructor declaration(s) associated with production(s) of syntax rule variable-reference

		//
		// Constructor associated with the following production(s)
		// variable-reference -> expression

		//

		public variable_reference (expression p_expression) : base ((uint) ProductionID._variable_reference_ID, (uint) production_kind.g_variable_reference_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public variable_reference () { }

		// Copy constructor

		public variable_reference (variable_reference p_variable_reference) : base (p_variable_reference.id, p_variable_reference.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variable_reference.appInfo;
			switch ((production_kind) p_variable_reference.kind)
			{
				case production_kind.g_variable_reference_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_variable_reference.m_expression != null) ? new expression (p_variable_reference.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variable_reference" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variable_reference (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variable-reference

		// Content changing function(s) associated with production(s) of syntax rule variable-reference

		//
		// Content changing function associated with following production(s)
		// variable-reference -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_variable_reference_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variable-reference
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variable-reference

		//
		// emit production tree node associated with any production of syntax rule variable-reference
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variable_reference_1:
					// emit syntax tree node associated with production
					// variable-reference: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variable-reference
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variable_reference (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variable_reference_1:
					// emit syntax tree node associated with production
					// variable-reference: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variable-reference

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variable-reference with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variable_reference.production_kind kind = (variable_reference.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variable_reference.production_kind.g_variable_reference_1:
					// traverse syntax tree node associated with production
					// variable-reference: expression

						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variable-reference
		//

		public void _init ()
		{
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variable-reference

		// counter of all nodes associated with syntax rule variable-reference
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variable-reference
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variable-reference

		// delegate function (callback) prototype associated with syntax rule variable-reference
		public delegate bool variable_reference_Callback (SyntaxTreeCallbackReason reason, variable_reference.production_kind kind, variable_reference p_variable_reference);

		// event associated with syntax rule variable-reference
		public event variable_reference_Callback variable_reference_Event;

		// event trigger associated with syntax rule variable-reference
		public bool Raise_variable_reference_Event (SyntaxTreeCallbackReason reason, variable_reference.production_kind kind, variable_reference p_variable_reference)
		{
			bool? status = variable_reference_Event?.Invoke (reason, kind, p_variable_reference);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variable-reference
		//
		// traverse syntax tree node associated with any production of syntax rule variable-reference
		//

		public void Traverse (variable_reference p_variable_reference)
		{
			if (p_variable_reference.isLocked())
				return;
			p_variable_reference.dolock();
			variable_reference.production_kind kind = (variable_reference.production_kind) p_variable_reference.kind;
			p_variable_reference.turn_reset ();
			if (Raise_variable_reference_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variable_reference))
			switch (kind)
			{
				case variable_reference.production_kind.g_variable_reference_1:
					// traverse syntax tree node associated with production
					// variable-reference: expression

					if (Raise_variable_reference_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_reference))
						Traverse (p_variable_reference.m_expression);
					p_variable_reference.turn_inc ();
					Raise_variable_reference_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variable_reference);
				break;
			}
			Raise_variable_reference_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variable_reference);
			p_variable_reference.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variable-reference
		//

		public void TraverseCommon (variable_reference p_variable_reference)
		{
			variable_reference.production_kind kind = (variable_reference.production_kind) p_variable_reference.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variable_reference))
			switch (kind)
			{
				case variable_reference.production_kind.g_variable_reference_1:
					// traverse syntax tree node associated with production
					// variable-reference: expression

						TraverseCommon (p_variable_reference.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variable_reference);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variable-reference

		//
		// create syntax tree node associated with production
		// variable-reference: expression

		//

		public variable_reference variable_reference_1 (expression p_expression)
		{
			variable_reference p_variable_reference_ref = new variable_reference(p_expression);
			p_expression.parent = p_variable_reference_ref;
			Raise_variable_reference_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variable_reference.production_kind.g_variable_reference_1, p_variable_reference_ref);
			return p_variable_reference_ref;
		}
		#endregion
	};
}
