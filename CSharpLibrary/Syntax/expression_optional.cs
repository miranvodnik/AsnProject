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
	// class associated with syntax rule expression-optional
	//

	[DataContract]
	public class	expression_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule expression-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule expression-optional
		{
			g_expression_optional_1 = 1,	// %empty

			g_expression_optional_2 = 2,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule expression-optional

		// markers associated with production: expression-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: expression-optional -> expression

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule expression-optional

		// Constructor declaration(s) associated with production(s) of syntax rule expression-optional

		//
		// Constructor associated with the following production(s)
		// expression-optional -> %empty

		//

		public expression_optional () : base ((uint) ProductionID._expression_optional_ID, (uint) production_kind.g_expression_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// expression-optional -> expression

		//

		public expression_optional (expression p_expression) : base ((uint) ProductionID._expression_optional_ID, (uint) production_kind.g_expression_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		// Copy constructor

		public expression_optional (expression_optional p_expression_optional) : base (p_expression_optional.id, p_expression_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_expression_optional.appInfo;
			switch ((production_kind) p_expression_optional.kind)
			{
				case production_kind.g_expression_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_expression_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_expression_optional.m_expression != null) ? new expression (p_expression_optional.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "expression_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new expression_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule expression-optional

		// Content changing function(s) associated with production(s) of syntax rule expression-optional

		//
		// Content changing function associated with following production(s)
		// expression-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// expression-optional -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule expression-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule expression-optional

		//
		// emit production tree node associated with any production of syntax rule expression-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_expression_optional_1:
					// emit syntax tree node associated with production
					// expression-optional: %empty

				break;
				case production_kind.g_expression_optional_2:
					// emit syntax tree node associated with production
					// expression-optional: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule expression-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "expression_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_expression_optional_1:
					// emit syntax tree node associated with production
					// expression-optional: %empty

				break;
				case production_kind.g_expression_optional_2:
					// emit syntax tree node associated with production
					// expression-optional: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule expression-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule expression-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			expression_optional.production_kind kind = (expression_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case expression_optional.production_kind.g_expression_optional_1:
					// traverse syntax tree node associated with production
					// expression-optional: %empty

				break;
				case expression_optional.production_kind.g_expression_optional_2:
					// traverse syntax tree node associated with production
					// expression-optional: expression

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
		// initialize object associated with syntax rule expression-optional
		//

		public void _init ()
		{
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule expression-optional

		// counter of all nodes associated with syntax rule expression-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule expression-optional
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule expression-optional

		// delegate function (callback) prototype associated with syntax rule expression-optional
		public delegate bool expression_optional_Callback (SyntaxTreeCallbackReason reason, expression_optional.production_kind kind, expression_optional p_expression_optional);

		// event associated with syntax rule expression-optional
		public event expression_optional_Callback expression_optional_Event;

		// event trigger associated with syntax rule expression-optional
		public bool Raise_expression_optional_Event (SyntaxTreeCallbackReason reason, expression_optional.production_kind kind, expression_optional p_expression_optional)
		{
			bool? status = expression_optional_Event?.Invoke (reason, kind, p_expression_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule expression-optional
		//
		// traverse syntax tree node associated with any production of syntax rule expression-optional
		//

		public void Traverse (expression_optional p_expression_optional)
		{
			if (p_expression_optional.isLocked())
				return;
			p_expression_optional.dolock();
			expression_optional.production_kind kind = (expression_optional.production_kind) p_expression_optional.kind;
			p_expression_optional.turn_reset ();
			if (Raise_expression_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_expression_optional))
			switch (kind)
			{
				case expression_optional.production_kind.g_expression_optional_1:
					// traverse syntax tree node associated with production
					// expression-optional: %empty

				break;
				case expression_optional.production_kind.g_expression_optional_2:
					// traverse syntax tree node associated with production
					// expression-optional: expression

					if (Raise_expression_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression_optional))
						Traverse (p_expression_optional.m_expression);
					p_expression_optional.turn_inc ();
					Raise_expression_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression_optional);
				break;
			}
			Raise_expression_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_expression_optional);
			p_expression_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule expression-optional
		//

		public void TraverseCommon (expression_optional p_expression_optional)
		{
			expression_optional.production_kind kind = (expression_optional.production_kind) p_expression_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_expression_optional))
			switch (kind)
			{
				case expression_optional.production_kind.g_expression_optional_1:
					// traverse syntax tree node associated with production
					// expression-optional: %empty

				break;
				case expression_optional.production_kind.g_expression_optional_2:
					// traverse syntax tree node associated with production
					// expression-optional: expression

						TraverseCommon (p_expression_optional.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_expression_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule expression-optional

		//
		// create syntax tree node associated with production
		// expression-optional: %empty

		//

		public expression_optional expression_optional_1 ()
		{
			expression_optional p_expression_optional_ref = new expression_optional();
			Raise_expression_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression_optional.production_kind.g_expression_optional_1, p_expression_optional_ref);
			return p_expression_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// expression-optional: expression

		//

		public expression_optional expression_optional_2 (expression p_expression)
		{
			expression_optional p_expression_optional_ref = new expression_optional(p_expression);
			p_expression.parent = p_expression_optional_ref;
			Raise_expression_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression_optional.production_kind.g_expression_optional_2, p_expression_optional_ref);
			return p_expression_optional_ref;
		}
		#endregion
	};
}
