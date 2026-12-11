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
	// class associated with syntax rule operator-modifier
	//

	[DataContract]
	public class	operator_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule operator-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule operator-modifier
		{
			g_operator_modifier_1 = 1,	// public

			g_operator_modifier_2 = 2,	// static

			g_operator_modifier_3 = 3,	// extern

			g_operator_modifier_4 = 4,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule operator-modifier

		// markers associated with production: operator-modifier -> public

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: operator-modifier -> static

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: operator-modifier -> extern

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: operator-modifier -> unsafe-modifier

		public enum production_marker_4 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule operator-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule operator-modifier

		//
		// Constructor associated with the following production(s)
		// operator-modifier -> public

		// operator-modifier -> static

		// operator-modifier -> extern

		//

		public operator_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._operator_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_operator_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_operator_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_static = p_token;
				break;
			case production_kind.g_operator_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_extern = p_token;
				break;
			default:
				{
					string[] args = new string[] { "operator_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// operator-modifier -> unsafe-modifier

		//

		public operator_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._operator_modifier_ID, (uint) production_kind.g_operator_modifier_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public operator_modifier () { }

		// Copy constructor

		public operator_modifier (operator_modifier p_operator_modifier) : base (p_operator_modifier.id, p_operator_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_operator_modifier.appInfo;
			switch ((production_kind) p_operator_modifier.kind)
			{
				case production_kind.g_operator_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_operator_modifier.m_public != null) ? new SyntaxTreeToken (p_operator_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_operator_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_static = (p_operator_modifier.m_static != null) ? new SyntaxTreeToken (p_operator_modifier.m_static) : null) != null) m_static.parent = this;
					break;
				case production_kind.g_operator_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_extern = (p_operator_modifier.m_extern != null) ? new SyntaxTreeToken (p_operator_modifier.m_extern) : null) != null) m_extern.parent = this;
					break;
				case production_kind.g_operator_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_operator_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_operator_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "operator_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new operator_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_public?.Dispose ();
			m_static?.Dispose ();
			m_extern?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule operator-modifier

		// Content changing function(s) associated with production(s) of syntax rule operator-modifier

		//
		// Content changing function associated with following production(s)
		// operator-modifier -> public

		// operator-modifier -> static

		// operator-modifier -> extern

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_operator_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_operator_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_static = p_token;
				break;
			case production_kind.g_operator_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_extern = p_token;
				break;
			default:
				{
					string[] args = new string[] { "operator_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// operator-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_operator_modifier_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule operator-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_static != null) && m_static.checkInclusion (element) ||
				(m_extern != null) && m_extern.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule operator-modifier

		//
		// emit production tree node associated with any production of syntax rule operator-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_operator_modifier_1:
					// emit syntax tree node associated with production
					// operator-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_operator_modifier_2:
					// emit syntax tree node associated with production
					// operator-modifier: static

					s += m_static.Emit (depth - 1);
				break;
				case production_kind.g_operator_modifier_3:
					// emit syntax tree node associated with production
					// operator-modifier: extern

					s += m_extern.Emit (depth - 1);
				break;
				case production_kind.g_operator_modifier_4:
					// emit syntax tree node associated with production
					// operator-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule operator-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "operator_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_operator_modifier_1:
					// emit syntax tree node associated with production
					// operator-modifier: public

					s += "public";
				break;
				case production_kind.g_operator_modifier_2:
					// emit syntax tree node associated with production
					// operator-modifier: static

					s += "static";
				break;
				case production_kind.g_operator_modifier_3:
					// emit syntax tree node associated with production
					// operator-modifier: extern

					s += "extern";
				break;
				case production_kind.g_operator_modifier_4:
					// emit syntax tree node associated with production
					// operator-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule operator-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule operator-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			operator_modifier.production_kind kind = (operator_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case operator_modifier.production_kind.g_operator_modifier_1:
					// traverse syntax tree node associated with production
					// operator-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case operator_modifier.production_kind.g_operator_modifier_2:
					// traverse syntax tree node associated with production
					// operator-modifier: static

						m_static.Visit (visitor, appData);
				break;
				case operator_modifier.production_kind.g_operator_modifier_3:
					// traverse syntax tree node associated with production
					// operator-modifier: extern

						m_extern.Visit (visitor, appData);
				break;
				case operator_modifier.production_kind.g_operator_modifier_4:
					// traverse syntax tree node associated with production
					// operator-modifier: unsafe-modifier

						m_unsafe_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_public?.reparent (this);
			m_static?.reparent (this);
			m_extern?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule operator-modifier
		//

		public void _init ()
		{
			m_public = null;
			m_static = null;
			m_extern = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule operator-modifier

		// counter of all nodes associated with syntax rule operator-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule operator-modifier
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_static")] public SyntaxTreeToken m_static { get; private set; }
		[DataMember (Name = "m_extern")] public SyntaxTreeToken m_extern { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule operator-modifier

		// delegate function (callback) prototype associated with syntax rule operator-modifier
		public delegate bool operator_modifier_Callback (SyntaxTreeCallbackReason reason, operator_modifier.production_kind kind, operator_modifier p_operator_modifier);

		// event associated with syntax rule operator-modifier
		public event operator_modifier_Callback operator_modifier_Event;

		// event trigger associated with syntax rule operator-modifier
		public bool Raise_operator_modifier_Event (SyntaxTreeCallbackReason reason, operator_modifier.production_kind kind, operator_modifier p_operator_modifier)
		{
			bool? status = operator_modifier_Event?.Invoke (reason, kind, p_operator_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule operator-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule operator-modifier
		//

		public void Traverse (operator_modifier p_operator_modifier)
		{
			if (p_operator_modifier.isLocked())
				return;
			p_operator_modifier.dolock();
			operator_modifier.production_kind kind = (operator_modifier.production_kind) p_operator_modifier.kind;
			p_operator_modifier.turn_reset ();
			if (Raise_operator_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_operator_modifier))
			switch (kind)
			{
				case operator_modifier.production_kind.g_operator_modifier_1:
					// traverse syntax tree node associated with production
					// operator-modifier: public

				break;
				case operator_modifier.production_kind.g_operator_modifier_2:
					// traverse syntax tree node associated with production
					// operator-modifier: static

				break;
				case operator_modifier.production_kind.g_operator_modifier_3:
					// traverse syntax tree node associated with production
					// operator-modifier: extern

				break;
				case operator_modifier.production_kind.g_operator_modifier_4:
					// traverse syntax tree node associated with production
					// operator-modifier: unsafe-modifier

					if (Raise_operator_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_modifier))
						Traverse (p_operator_modifier.m_unsafe_modifier);
					p_operator_modifier.turn_inc ();
					Raise_operator_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_operator_modifier);
				break;
			}
			Raise_operator_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_operator_modifier);
			p_operator_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule operator-modifier
		//

		public void TraverseCommon (operator_modifier p_operator_modifier)
		{
			operator_modifier.production_kind kind = (operator_modifier.production_kind) p_operator_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_operator_modifier))
			switch (kind)
			{
				case operator_modifier.production_kind.g_operator_modifier_1:
					// traverse syntax tree node associated with production
					// operator-modifier: public

						TraverseCommon (p_operator_modifier.m_public);
				break;
				case operator_modifier.production_kind.g_operator_modifier_2:
					// traverse syntax tree node associated with production
					// operator-modifier: static

						TraverseCommon (p_operator_modifier.m_static);
				break;
				case operator_modifier.production_kind.g_operator_modifier_3:
					// traverse syntax tree node associated with production
					// operator-modifier: extern

						TraverseCommon (p_operator_modifier.m_extern);
				break;
				case operator_modifier.production_kind.g_operator_modifier_4:
					// traverse syntax tree node associated with production
					// operator-modifier: unsafe-modifier

						TraverseCommon (p_operator_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_operator_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule operator-modifier

		//
		// create syntax tree node associated with production
		// operator-modifier: public

		//

		public operator_modifier operator_modifier_1 (SyntaxTreeToken p_token)
		{
			operator_modifier p_operator_modifier_ref = new operator_modifier(p_token, 1);
			p_token.parent = p_operator_modifier_ref;
			Raise_operator_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_modifier.production_kind.g_operator_modifier_1, p_operator_modifier_ref);
			return p_operator_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-modifier: static

		//

		public operator_modifier operator_modifier_2 (SyntaxTreeToken p_token)
		{
			operator_modifier p_operator_modifier_ref = new operator_modifier(p_token, 2);
			p_token.parent = p_operator_modifier_ref;
			Raise_operator_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_modifier.production_kind.g_operator_modifier_2, p_operator_modifier_ref);
			return p_operator_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-modifier: extern

		//

		public operator_modifier operator_modifier_3 (SyntaxTreeToken p_token)
		{
			operator_modifier p_operator_modifier_ref = new operator_modifier(p_token, 3);
			p_token.parent = p_operator_modifier_ref;
			Raise_operator_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_modifier.production_kind.g_operator_modifier_3, p_operator_modifier_ref);
			return p_operator_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// operator-modifier: unsafe-modifier

		//

		public operator_modifier operator_modifier_4 (unsafe_modifier p_unsafe_modifier)
		{
			operator_modifier p_operator_modifier_ref = new operator_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_operator_modifier_ref;
			Raise_operator_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, operator_modifier.production_kind.g_operator_modifier_4, p_operator_modifier_ref);
			return p_operator_modifier_ref;
		}
		#endregion
	};
}
