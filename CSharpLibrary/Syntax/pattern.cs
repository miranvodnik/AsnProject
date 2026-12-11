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
	// class associated with syntax rule pattern
	//

	[DataContract]
	public class	pattern : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule pattern
		public enum production_kind : ushort	// enumerated production(s) of syntax rule pattern
		{
			g_pattern_1 = 1,	// declaration-pattern

			g_pattern_2 = 2,	// constant-pattern

			g_pattern_3 = 3,	// var-pattern

		};
		#endregion
		#region production markers associated with the syntax rule pattern

		// markers associated with production: pattern -> declaration-pattern

		public enum production_marker_1 : ushort
		{
			m_declaration_pattern,
			final
		};

		// markers associated with production: pattern -> constant-pattern

		public enum production_marker_2 : ushort
		{
			m_constant_pattern,
			final
		};

		// markers associated with production: pattern -> var-pattern

		public enum production_marker_3 : ushort
		{
			m_var_pattern,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule pattern

		// Constructor declaration(s) associated with production(s) of syntax rule pattern

		//
		// Constructor associated with the following production(s)
		// pattern -> declaration-pattern

		//

		public pattern (declaration_pattern p_declaration_pattern) : base ((uint) ProductionID._pattern_ID, (uint) production_kind.g_pattern_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_declaration_pattern = p_declaration_pattern;
		}

		//
		// Constructor associated with the following production(s)
		// pattern -> constant-pattern

		//

		public pattern (constant_pattern p_constant_pattern) : base ((uint) ProductionID._pattern_ID, (uint) production_kind.g_pattern_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constant_pattern = p_constant_pattern;
		}

		//
		// Constructor associated with the following production(s)
		// pattern -> var-pattern

		//

		public pattern (var_pattern p_var_pattern) : base ((uint) ProductionID._pattern_ID, (uint) production_kind.g_pattern_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_var_pattern = p_var_pattern;
		}

		public pattern () { }

		// Copy constructor

		public pattern (pattern p_pattern) : base (p_pattern.id, p_pattern.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_pattern.appInfo;
			switch ((production_kind) p_pattern.kind)
			{
				case production_kind.g_pattern_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_declaration_pattern = (p_pattern.m_declaration_pattern != null) ? new declaration_pattern (p_pattern.m_declaration_pattern) : null) != null) m_declaration_pattern.parent = this;
					break;
				case production_kind.g_pattern_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constant_pattern = (p_pattern.m_constant_pattern != null) ? new constant_pattern (p_pattern.m_constant_pattern) : null) != null) m_constant_pattern.parent = this;
					break;
				case production_kind.g_pattern_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_var_pattern = (p_pattern.m_var_pattern != null) ? new var_pattern (p_pattern.m_var_pattern) : null) != null) m_var_pattern.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "pattern" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new pattern (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_declaration_pattern?.Dispose ();
			m_constant_pattern?.Dispose ();
			m_var_pattern?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule pattern

		// Content changing function(s) associated with production(s) of syntax rule pattern

		//
		// Content changing function associated with following production(s)
		// pattern -> declaration-pattern

		//

		public void change(declaration_pattern p_declaration_pattern)
		{
			_init ();
			this.kind = (uint) production_kind.g_pattern_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_declaration_pattern = p_declaration_pattern;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// pattern -> constant-pattern

		//

		public void change(constant_pattern p_constant_pattern)
		{
			_init ();
			this.kind = (uint) production_kind.g_pattern_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constant_pattern = p_constant_pattern;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// pattern -> var-pattern

		//

		public void change(var_pattern p_var_pattern)
		{
			_init ();
			this.kind = (uint) production_kind.g_pattern_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_var_pattern = p_var_pattern;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule pattern
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_declaration_pattern != null) && m_declaration_pattern.checkInclusion (element) ||
				(m_constant_pattern != null) && m_constant_pattern.checkInclusion (element) ||
				(m_var_pattern != null) && m_var_pattern.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule pattern

		//
		// emit production tree node associated with any production of syntax rule pattern
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_pattern_1:
					// emit syntax tree node associated with production
					// pattern: declaration-pattern

					s += m_declaration_pattern.Emit (depth - 1);
				break;
				case production_kind.g_pattern_2:
					// emit syntax tree node associated with production
					// pattern: constant-pattern

					s += m_constant_pattern.Emit (depth - 1);
				break;
				case production_kind.g_pattern_3:
					// emit syntax tree node associated with production
					// pattern: var-pattern

					s += m_var_pattern.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule pattern
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "pattern (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_pattern_1:
					// emit syntax tree node associated with production
					// pattern: declaration-pattern

					s += m_declaration_pattern.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_pattern_2:
					// emit syntax tree node associated with production
					// pattern: constant-pattern

					s += m_constant_pattern.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_pattern_3:
					// emit syntax tree node associated with production
					// pattern: var-pattern

					s += m_var_pattern.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule pattern

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule pattern with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			pattern.production_kind kind = (pattern.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case pattern.production_kind.g_pattern_1:
					// traverse syntax tree node associated with production
					// pattern: declaration-pattern

						m_declaration_pattern.Visit (visitor, appData);
				break;
				case pattern.production_kind.g_pattern_2:
					// traverse syntax tree node associated with production
					// pattern: constant-pattern

						m_constant_pattern.Visit (visitor, appData);
				break;
				case pattern.production_kind.g_pattern_3:
					// traverse syntax tree node associated with production
					// pattern: var-pattern

						m_var_pattern.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_declaration_pattern?.reparent (this);
			m_constant_pattern?.reparent (this);
			m_var_pattern?.reparent (this);
		}

		//
		// initialize object associated with syntax rule pattern
		//

		public void _init ()
		{
			m_declaration_pattern = null;
			m_constant_pattern = null;
			m_var_pattern = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule pattern

		// counter of all nodes associated with syntax rule pattern
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule pattern
		[DataMember (Name = "m_declaration_pattern")] public declaration_pattern m_declaration_pattern { get; private set; }
		[DataMember (Name = "m_constant_pattern")] public constant_pattern m_constant_pattern { get; private set; }
		[DataMember (Name = "m_var_pattern")] public var_pattern m_var_pattern { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule pattern

		// delegate function (callback) prototype associated with syntax rule pattern
		public delegate bool pattern_Callback (SyntaxTreeCallbackReason reason, pattern.production_kind kind, pattern p_pattern);

		// event associated with syntax rule pattern
		public event pattern_Callback pattern_Event;

		// event trigger associated with syntax rule pattern
		public bool Raise_pattern_Event (SyntaxTreeCallbackReason reason, pattern.production_kind kind, pattern p_pattern)
		{
			bool? status = pattern_Event?.Invoke (reason, kind, p_pattern);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule pattern
		//
		// traverse syntax tree node associated with any production of syntax rule pattern
		//

		public void Traverse (pattern p_pattern)
		{
			if (p_pattern.isLocked())
				return;
			p_pattern.dolock();
			pattern.production_kind kind = (pattern.production_kind) p_pattern.kind;
			p_pattern.turn_reset ();
			if (Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_pattern))
			switch (kind)
			{
				case pattern.production_kind.g_pattern_1:
					// traverse syntax tree node associated with production
					// pattern: declaration-pattern

					if (Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pattern))
						Traverse (p_pattern.m_declaration_pattern);
					p_pattern.turn_inc ();
					Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pattern);
				break;
				case pattern.production_kind.g_pattern_2:
					// traverse syntax tree node associated with production
					// pattern: constant-pattern

					if (Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pattern))
						Traverse (p_pattern.m_constant_pattern);
					p_pattern.turn_inc ();
					Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pattern);
				break;
				case pattern.production_kind.g_pattern_3:
					// traverse syntax tree node associated with production
					// pattern: var-pattern

					if (Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pattern))
						Traverse (p_pattern.m_var_pattern);
					p_pattern.turn_inc ();
					Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pattern);
				break;
			}
			Raise_pattern_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_pattern);
			p_pattern.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule pattern
		//

		public void TraverseCommon (pattern p_pattern)
		{
			pattern.production_kind kind = (pattern.production_kind) p_pattern.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_pattern))
			switch (kind)
			{
				case pattern.production_kind.g_pattern_1:
					// traverse syntax tree node associated with production
					// pattern: declaration-pattern

						TraverseCommon (p_pattern.m_declaration_pattern);
				break;
				case pattern.production_kind.g_pattern_2:
					// traverse syntax tree node associated with production
					// pattern: constant-pattern

						TraverseCommon (p_pattern.m_constant_pattern);
				break;
				case pattern.production_kind.g_pattern_3:
					// traverse syntax tree node associated with production
					// pattern: var-pattern

						TraverseCommon (p_pattern.m_var_pattern);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_pattern);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule pattern

		//
		// create syntax tree node associated with production
		// pattern: declaration-pattern

		//

		public pattern pattern_1 (declaration_pattern p_declaration_pattern)
		{
			pattern p_pattern_ref = new pattern(p_declaration_pattern);
			p_declaration_pattern.parent = p_pattern_ref;
			Raise_pattern_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pattern.production_kind.g_pattern_1, p_pattern_ref);
			return p_pattern_ref;
		}

		//
		// create syntax tree node associated with production
		// pattern: constant-pattern

		//

		public pattern pattern_2 (constant_pattern p_constant_pattern)
		{
			pattern p_pattern_ref = new pattern(p_constant_pattern);
			p_constant_pattern.parent = p_pattern_ref;
			Raise_pattern_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pattern.production_kind.g_pattern_2, p_pattern_ref);
			return p_pattern_ref;
		}

		//
		// create syntax tree node associated with production
		// pattern: var-pattern

		//

		public pattern pattern_3 (var_pattern p_var_pattern)
		{
			pattern p_pattern_ref = new pattern(p_var_pattern);
			p_var_pattern.parent = p_pattern_ref;
			Raise_pattern_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pattern.production_kind.g_pattern_3, p_pattern_ref);
			return p_pattern_ref;
		}
		#endregion
	};
}
