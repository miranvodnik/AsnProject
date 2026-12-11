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
	// class associated with syntax rule constant-pattern
	//

	[DataContract]
	public class	constant_pattern : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constant-pattern
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constant-pattern
		{
			g_constant_pattern_1 = 1,	// constant-expression

		};
		#endregion
		#region production markers associated with the syntax rule constant-pattern

		// markers associated with production: constant-pattern -> constant-expression

		public enum production_marker_1 : ushort
		{
			m_constant_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constant-pattern

		// Constructor declaration(s) associated with production(s) of syntax rule constant-pattern

		//
		// Constructor associated with the following production(s)
		// constant-pattern -> constant-expression

		//

		public constant_pattern (constant_expression p_constant_expression) : base ((uint) ProductionID._constant_pattern_ID, (uint) production_kind.g_constant_pattern_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constant_expression = p_constant_expression;
		}

		public constant_pattern () { }

		// Copy constructor

		public constant_pattern (constant_pattern p_constant_pattern) : base (p_constant_pattern.id, p_constant_pattern.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constant_pattern.appInfo;
			switch ((production_kind) p_constant_pattern.kind)
			{
				case production_kind.g_constant_pattern_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constant_expression = (p_constant_pattern.m_constant_expression != null) ? new constant_expression (p_constant_pattern.m_constant_expression) : null) != null) m_constant_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constant_pattern" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constant_pattern (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_constant_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constant-pattern

		// Content changing function(s) associated with production(s) of syntax rule constant-pattern

		//
		// Content changing function associated with following production(s)
		// constant-pattern -> constant-expression

		//

		public void change(constant_expression p_constant_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_constant_pattern_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constant_expression = p_constant_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constant-pattern
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_constant_expression != null) && m_constant_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constant-pattern

		//
		// emit production tree node associated with any production of syntax rule constant-pattern
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constant_pattern_1:
					// emit syntax tree node associated with production
					// constant-pattern: constant-expression

					s += m_constant_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constant-pattern
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constant_pattern (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constant_pattern_1:
					// emit syntax tree node associated with production
					// constant-pattern: constant-expression

					s += m_constant_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constant-pattern

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constant-pattern with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constant_pattern.production_kind kind = (constant_pattern.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constant_pattern.production_kind.g_constant_pattern_1:
					// traverse syntax tree node associated with production
					// constant-pattern: constant-expression

						m_constant_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_constant_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constant-pattern
		//

		public void _init ()
		{
			m_constant_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constant-pattern

		// counter of all nodes associated with syntax rule constant-pattern
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constant-pattern
		[DataMember (Name = "m_constant_expression")] public constant_expression m_constant_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constant-pattern

		// delegate function (callback) prototype associated with syntax rule constant-pattern
		public delegate bool constant_pattern_Callback (SyntaxTreeCallbackReason reason, constant_pattern.production_kind kind, constant_pattern p_constant_pattern);

		// event associated with syntax rule constant-pattern
		public event constant_pattern_Callback constant_pattern_Event;

		// event trigger associated with syntax rule constant-pattern
		public bool Raise_constant_pattern_Event (SyntaxTreeCallbackReason reason, constant_pattern.production_kind kind, constant_pattern p_constant_pattern)
		{
			bool? status = constant_pattern_Event?.Invoke (reason, kind, p_constant_pattern);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constant-pattern
		//
		// traverse syntax tree node associated with any production of syntax rule constant-pattern
		//

		public void Traverse (constant_pattern p_constant_pattern)
		{
			if (p_constant_pattern.isLocked())
				return;
			p_constant_pattern.dolock();
			constant_pattern.production_kind kind = (constant_pattern.production_kind) p_constant_pattern.kind;
			p_constant_pattern.turn_reset ();
			if (Raise_constant_pattern_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constant_pattern))
			switch (kind)
			{
				case constant_pattern.production_kind.g_constant_pattern_1:
					// traverse syntax tree node associated with production
					// constant-pattern: constant-expression

					if (Raise_constant_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_pattern))
						Traverse (p_constant_pattern.m_constant_expression);
					p_constant_pattern.turn_inc ();
					Raise_constant_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constant_pattern);
				break;
			}
			Raise_constant_pattern_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constant_pattern);
			p_constant_pattern.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constant-pattern
		//

		public void TraverseCommon (constant_pattern p_constant_pattern)
		{
			constant_pattern.production_kind kind = (constant_pattern.production_kind) p_constant_pattern.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constant_pattern))
			switch (kind)
			{
				case constant_pattern.production_kind.g_constant_pattern_1:
					// traverse syntax tree node associated with production
					// constant-pattern: constant-expression

						TraverseCommon (p_constant_pattern.m_constant_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constant_pattern);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constant-pattern

		//
		// create syntax tree node associated with production
		// constant-pattern: constant-expression

		//

		public constant_pattern constant_pattern_1 (constant_expression p_constant_expression)
		{
			constant_pattern p_constant_pattern_ref = new constant_pattern(p_constant_expression);
			p_constant_expression.parent = p_constant_pattern_ref;
			Raise_constant_pattern_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constant_pattern.production_kind.g_constant_pattern_1, p_constant_pattern_ref);
			return p_constant_pattern_ref;
		}
		#endregion
	};
}
