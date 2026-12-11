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
	// class associated with syntax rule var-pattern
	//

	[DataContract]
	public class	var_pattern : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule var-pattern
		public enum production_kind : ushort	// enumerated production(s) of syntax rule var-pattern
		{
			g_var_pattern_1 = 1,	// var designation

		};
		#endregion
		#region production markers associated with the syntax rule var-pattern

		// markers associated with production: var-pattern -> var designation

		public enum production_marker_1 : ushort
		{
			m_designation,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule var-pattern

		// Constructor declaration(s) associated with production(s) of syntax rule var-pattern

		//
		// Constructor associated with the following production(s)
		// var-pattern -> var designation

		//

		public var_pattern (SyntaxTreeToken p_token, designation p_designation) : base ((uint) ProductionID._var_pattern_ID, (uint) production_kind.g_var_pattern_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_var = p_token;
			children[1] = m_designation = p_designation;
		}

		public var_pattern () { }

		// Copy constructor

		public var_pattern (var_pattern p_var_pattern) : base (p_var_pattern.id, p_var_pattern.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_var_pattern.appInfo;
			switch ((production_kind) p_var_pattern.kind)
			{
				case production_kind.g_var_pattern_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_var = (p_var_pattern.m_var != null) ? new SyntaxTreeToken (p_var_pattern.m_var) : null) != null) m_var.parent = this;
					if ((children [1] = m_designation = (p_var_pattern.m_designation != null) ? new designation (p_var_pattern.m_designation) : null) != null) m_designation.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "var_pattern" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new var_pattern (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_var?.Dispose ();
			m_designation?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule var-pattern

		// Content changing function(s) associated with production(s) of syntax rule var-pattern

		//
		// Content changing function associated with following production(s)
		// var-pattern -> var designation

		//

		public void change(SyntaxTreeToken p_token, designation p_designation)
		{
			_init ();
			this.kind = (uint) production_kind.g_var_pattern_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_var = p_token;
			children [1] = m_designation = p_designation;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule var-pattern
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_var != null) && m_var.checkInclusion (element) ||
				(m_designation != null) && m_designation.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule var-pattern

		//
		// emit production tree node associated with any production of syntax rule var-pattern
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_var_pattern_1:
					// emit syntax tree node associated with production
					// var-pattern: var designation

					s += m_var.Emit (depth - 1);
					s += " ";
					s += m_designation.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule var-pattern
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "var_pattern (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_var_pattern_1:
					// emit syntax tree node associated with production
					// var-pattern: var designation

					s += "var";
					s += ' ';
					s += m_designation.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule var-pattern

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule var-pattern with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			var_pattern.production_kind kind = (var_pattern.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case var_pattern.production_kind.g_var_pattern_1:
					// traverse syntax tree node associated with production
					// var-pattern: var designation

						m_var.Visit (visitor, appData);
						m_designation.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_var?.reparent (this);
			m_designation?.reparent (this);
		}

		//
		// initialize object associated with syntax rule var-pattern
		//

		public void _init ()
		{
			m_var = null;
			m_designation = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule var-pattern

		// counter of all nodes associated with syntax rule var-pattern
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule var-pattern
		[DataMember (Name = "m_var")] public SyntaxTreeToken m_var { get; private set; }
		[DataMember (Name = "m_designation")] public designation m_designation { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule var-pattern

		// delegate function (callback) prototype associated with syntax rule var-pattern
		public delegate bool var_pattern_Callback (SyntaxTreeCallbackReason reason, var_pattern.production_kind kind, var_pattern p_var_pattern);

		// event associated with syntax rule var-pattern
		public event var_pattern_Callback var_pattern_Event;

		// event trigger associated with syntax rule var-pattern
		public bool Raise_var_pattern_Event (SyntaxTreeCallbackReason reason, var_pattern.production_kind kind, var_pattern p_var_pattern)
		{
			bool? status = var_pattern_Event?.Invoke (reason, kind, p_var_pattern);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule var-pattern
		//
		// traverse syntax tree node associated with any production of syntax rule var-pattern
		//

		public void Traverse (var_pattern p_var_pattern)
		{
			if (p_var_pattern.isLocked())
				return;
			p_var_pattern.dolock();
			var_pattern.production_kind kind = (var_pattern.production_kind) p_var_pattern.kind;
			p_var_pattern.turn_reset ();
			if (Raise_var_pattern_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_var_pattern))
			switch (kind)
			{
				case var_pattern.production_kind.g_var_pattern_1:
					// traverse syntax tree node associated with production
					// var-pattern: var designation

					if (Raise_var_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_var_pattern))
						Traverse (p_var_pattern.m_designation);
					p_var_pattern.turn_inc ();
					Raise_var_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_var_pattern);
				break;
			}
			Raise_var_pattern_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_var_pattern);
			p_var_pattern.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule var-pattern
		//

		public void TraverseCommon (var_pattern p_var_pattern)
		{
			var_pattern.production_kind kind = (var_pattern.production_kind) p_var_pattern.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_var_pattern))
			switch (kind)
			{
				case var_pattern.production_kind.g_var_pattern_1:
					// traverse syntax tree node associated with production
					// var-pattern: var designation

						TraverseCommon (p_var_pattern.m_var);
						TraverseCommon (p_var_pattern.m_designation);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_var_pattern);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule var-pattern

		//
		// create syntax tree node associated with production
		// var-pattern: var designation

		//

		public var_pattern var_pattern_1 (SyntaxTreeToken p_token, designation p_designation)
		{
			var_pattern p_var_pattern_ref = new var_pattern(p_token, p_designation);
			p_token.parent = p_var_pattern_ref;
			p_designation.parent = p_var_pattern_ref;
			Raise_var_pattern_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, var_pattern.production_kind.g_var_pattern_1, p_var_pattern_ref);
			return p_var_pattern_ref;
		}
		#endregion
	};
}
