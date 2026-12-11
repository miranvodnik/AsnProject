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
	// class associated with syntax rule extern-alias-directives-optional
	//

	[DataContract]
	public class	extern_alias_directives_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule extern-alias-directives-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule extern-alias-directives-optional
		{
			g_extern_alias_directives_optional_1 = 1,	// %empty

			g_extern_alias_directives_optional_2 = 2,	// extern-alias-directives

		};
		#endregion
		#region production markers associated with the syntax rule extern-alias-directives-optional

		// markers associated with production: extern-alias-directives-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: extern-alias-directives-optional -> extern-alias-directives

		public enum production_marker_2 : ushort
		{
			m_extern_alias_directives,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule extern-alias-directives-optional

		// Constructor declaration(s) associated with production(s) of syntax rule extern-alias-directives-optional

		//
		// Constructor associated with the following production(s)
		// extern-alias-directives-optional -> %empty

		//

		public extern_alias_directives_optional () : base ((uint) ProductionID._extern_alias_directives_optional_ID, (uint) production_kind.g_extern_alias_directives_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// extern-alias-directives-optional -> extern-alias-directives

		//

		public extern_alias_directives_optional (extern_alias_directives p_extern_alias_directives) : base ((uint) ProductionID._extern_alias_directives_optional_ID, (uint) production_kind.g_extern_alias_directives_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_extern_alias_directives = p_extern_alias_directives;
		}

		// Copy constructor

		public extern_alias_directives_optional (extern_alias_directives_optional p_extern_alias_directives_optional) : base (p_extern_alias_directives_optional.id, p_extern_alias_directives_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_extern_alias_directives_optional.appInfo;
			switch ((production_kind) p_extern_alias_directives_optional.kind)
			{
				case production_kind.g_extern_alias_directives_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_extern_alias_directives_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_extern_alias_directives = (p_extern_alias_directives_optional.m_extern_alias_directives != null) ? new extern_alias_directives (p_extern_alias_directives_optional.m_extern_alias_directives) : null) != null) m_extern_alias_directives.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "extern_alias_directives_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new extern_alias_directives_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_extern_alias_directives?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule extern-alias-directives-optional

		// Content changing function(s) associated with production(s) of syntax rule extern-alias-directives-optional

		//
		// Content changing function associated with following production(s)
		// extern-alias-directives-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_alias_directives_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// extern-alias-directives-optional -> extern-alias-directives

		//

		public void change(extern_alias_directives p_extern_alias_directives)
		{
			_init ();
			this.kind = (uint) production_kind.g_extern_alias_directives_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_extern_alias_directives = p_extern_alias_directives;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule extern-alias-directives-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_extern_alias_directives != null) && m_extern_alias_directives.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule extern-alias-directives-optional

		//
		// emit production tree node associated with any production of syntax rule extern-alias-directives-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_extern_alias_directives_optional_1:
					// emit syntax tree node associated with production
					// extern-alias-directives-optional: %empty

				break;
				case production_kind.g_extern_alias_directives_optional_2:
					// emit syntax tree node associated with production
					// extern-alias-directives-optional: extern-alias-directives

					s += m_extern_alias_directives.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule extern-alias-directives-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "extern_alias_directives_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_extern_alias_directives_optional_1:
					// emit syntax tree node associated with production
					// extern-alias-directives-optional: %empty

				break;
				case production_kind.g_extern_alias_directives_optional_2:
					// emit syntax tree node associated with production
					// extern-alias-directives-optional: extern-alias-directives

					s += m_extern_alias_directives.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule extern-alias-directives-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directives-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			extern_alias_directives_optional.production_kind kind = (extern_alias_directives_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_1:
					// traverse syntax tree node associated with production
					// extern-alias-directives-optional: %empty

				break;
				case extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_2:
					// traverse syntax tree node associated with production
					// extern-alias-directives-optional: extern-alias-directives

						m_extern_alias_directives.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_extern_alias_directives?.reparent (this);
		}

		//
		// initialize object associated with syntax rule extern-alias-directives-optional
		//

		public void _init ()
		{
			m_extern_alias_directives = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule extern-alias-directives-optional

		// counter of all nodes associated with syntax rule extern-alias-directives-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule extern-alias-directives-optional
		[DataMember (Name = "m_extern_alias_directives")] public extern_alias_directives m_extern_alias_directives { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule extern-alias-directives-optional

		// delegate function (callback) prototype associated with syntax rule extern-alias-directives-optional
		public delegate bool extern_alias_directives_optional_Callback (SyntaxTreeCallbackReason reason, extern_alias_directives_optional.production_kind kind, extern_alias_directives_optional p_extern_alias_directives_optional);

		// event associated with syntax rule extern-alias-directives-optional
		public event extern_alias_directives_optional_Callback extern_alias_directives_optional_Event;

		// event trigger associated with syntax rule extern-alias-directives-optional
		public bool Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason reason, extern_alias_directives_optional.production_kind kind, extern_alias_directives_optional p_extern_alias_directives_optional)
		{
			bool? status = extern_alias_directives_optional_Event?.Invoke (reason, kind, p_extern_alias_directives_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule extern-alias-directives-optional
		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directives-optional
		//

		public void Traverse (extern_alias_directives_optional p_extern_alias_directives_optional)
		{
			if (p_extern_alias_directives_optional.isLocked())
				return;
			p_extern_alias_directives_optional.dolock();
			extern_alias_directives_optional.production_kind kind = (extern_alias_directives_optional.production_kind) p_extern_alias_directives_optional.kind;
			p_extern_alias_directives_optional.turn_reset ();
			if (Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_extern_alias_directives_optional))
			switch (kind)
			{
				case extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_1:
					// traverse syntax tree node associated with production
					// extern-alias-directives-optional: %empty

				break;
				case extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_2:
					// traverse syntax tree node associated with production
					// extern-alias-directives-optional: extern-alias-directives

					if (Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_extern_alias_directives_optional))
						Traverse (p_extern_alias_directives_optional.m_extern_alias_directives);
					p_extern_alias_directives_optional.turn_inc ();
					Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_extern_alias_directives_optional);
				break;
			}
			Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_extern_alias_directives_optional);
			p_extern_alias_directives_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule extern-alias-directives-optional
		//

		public void TraverseCommon (extern_alias_directives_optional p_extern_alias_directives_optional)
		{
			extern_alias_directives_optional.production_kind kind = (extern_alias_directives_optional.production_kind) p_extern_alias_directives_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_extern_alias_directives_optional))
			switch (kind)
			{
				case extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_1:
					// traverse syntax tree node associated with production
					// extern-alias-directives-optional: %empty

				break;
				case extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_2:
					// traverse syntax tree node associated with production
					// extern-alias-directives-optional: extern-alias-directives

						TraverseCommon (p_extern_alias_directives_optional.m_extern_alias_directives);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_extern_alias_directives_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule extern-alias-directives-optional

		//
		// create syntax tree node associated with production
		// extern-alias-directives-optional: %empty

		//

		public extern_alias_directives_optional extern_alias_directives_optional_1 ()
		{
			extern_alias_directives_optional p_extern_alias_directives_optional_ref = new extern_alias_directives_optional();
			Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_1, p_extern_alias_directives_optional_ref);
			return p_extern_alias_directives_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// extern-alias-directives-optional: extern-alias-directives

		//

		public extern_alias_directives_optional extern_alias_directives_optional_2 (extern_alias_directives p_extern_alias_directives)
		{
			extern_alias_directives_optional p_extern_alias_directives_optional_ref = new extern_alias_directives_optional(p_extern_alias_directives);
			p_extern_alias_directives.parent = p_extern_alias_directives_optional_ref;
			Raise_extern_alias_directives_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, extern_alias_directives_optional.production_kind.g_extern_alias_directives_optional_2, p_extern_alias_directives_optional_ref);
			return p_extern_alias_directives_optional_ref;
		}
		#endregion
	};
}
