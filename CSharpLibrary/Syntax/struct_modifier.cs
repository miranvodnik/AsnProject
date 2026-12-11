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
	// class associated with syntax rule struct-modifier
	//

	[DataContract]
	public class	struct_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule struct-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule struct-modifier
		{
			g_struct_modifier_1 = 1,	// new

			g_struct_modifier_2 = 2,	// public

			g_struct_modifier_3 = 3,	// protected

			g_struct_modifier_4 = 4,	// internal

			g_struct_modifier_5 = 5,	// private

			g_struct_modifier_6 = 6,	// readonly

			g_struct_modifier_7 = 7,	// unsafe-modifier

		};
		#endregion
		#region production markers associated with the syntax rule struct-modifier

		// markers associated with production: struct-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: struct-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: struct-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: struct-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: struct-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: struct-modifier -> readonly

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: struct-modifier -> unsafe-modifier

		public enum production_marker_7 : ushort
		{
			m_unsafe_modifier,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule struct-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule struct-modifier

		//
		// Constructor associated with the following production(s)
		// struct-modifier -> new

		// struct-modifier -> public

		// struct-modifier -> protected

		// struct-modifier -> internal

		// struct-modifier -> private

		// struct-modifier -> readonly

		//

		public struct_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._struct_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_struct_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_struct_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_struct_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_struct_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_struct_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			case production_kind.g_struct_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_readonly = p_token;
				break;
			default:
				{
					string[] args = new string[] { "struct_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		//
		// Constructor associated with the following production(s)
		// struct-modifier -> unsafe-modifier

		//

		public struct_modifier (unsafe_modifier p_unsafe_modifier) : base ((uint) ProductionID._struct_modifier_ID, (uint) production_kind.g_struct_modifier_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_unsafe_modifier = p_unsafe_modifier;
		}

		public struct_modifier () { }

		// Copy constructor

		public struct_modifier (struct_modifier p_struct_modifier) : base (p_struct_modifier.id, p_struct_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_struct_modifier.appInfo;
			switch ((production_kind) p_struct_modifier.kind)
			{
				case production_kind.g_struct_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_struct_modifier.m_new != null) ? new SyntaxTreeToken (p_struct_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_struct_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_struct_modifier.m_public != null) ? new SyntaxTreeToken (p_struct_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_struct_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_struct_modifier.m_protected != null) ? new SyntaxTreeToken (p_struct_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_struct_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_struct_modifier.m_internal != null) ? new SyntaxTreeToken (p_struct_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_struct_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_struct_modifier.m_private != null) ? new SyntaxTreeToken (p_struct_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				case production_kind.g_struct_modifier_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_readonly = (p_struct_modifier.m_readonly != null) ? new SyntaxTreeToken (p_struct_modifier.m_readonly) : null) != null) m_readonly.parent = this;
					break;
				case production_kind.g_struct_modifier_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_unsafe_modifier = (p_struct_modifier.m_unsafe_modifier != null) ? new unsafe_modifier (p_struct_modifier.m_unsafe_modifier) : null) != null) m_unsafe_modifier.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "struct_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new struct_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();
			m_readonly?.Dispose ();
			m_unsafe_modifier?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule struct-modifier

		// Content changing function(s) associated with production(s) of syntax rule struct-modifier

		//
		// Content changing function associated with following production(s)
		// struct-modifier -> new

		// struct-modifier -> public

		// struct-modifier -> protected

		// struct-modifier -> internal

		// struct-modifier -> private

		// struct-modifier -> readonly

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_struct_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_struct_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_struct_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_struct_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_struct_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			case production_kind.g_struct_modifier_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_readonly = p_token;
				break;
			default:
				{
					string[] args = new string[] { "struct_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// struct-modifier -> unsafe-modifier

		//

		public void change(unsafe_modifier p_unsafe_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_struct_modifier_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_unsafe_modifier = p_unsafe_modifier;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule struct-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				(m_readonly != null) && m_readonly.checkInclusion (element) ||
				(m_unsafe_modifier != null) && m_unsafe_modifier.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule struct-modifier

		//
		// emit production tree node associated with any production of syntax rule struct-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_struct_modifier_1:
					// emit syntax tree node associated with production
					// struct-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_struct_modifier_2:
					// emit syntax tree node associated with production
					// struct-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_struct_modifier_3:
					// emit syntax tree node associated with production
					// struct-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_struct_modifier_4:
					// emit syntax tree node associated with production
					// struct-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_struct_modifier_5:
					// emit syntax tree node associated with production
					// struct-modifier: private

					s += m_private.Emit (depth - 1);
				break;
				case production_kind.g_struct_modifier_6:
					// emit syntax tree node associated with production
					// struct-modifier: readonly

					s += m_readonly.Emit (depth - 1);
				break;
				case production_kind.g_struct_modifier_7:
					// emit syntax tree node associated with production
					// struct-modifier: unsafe-modifier

					s += m_unsafe_modifier.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule struct-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "struct_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_struct_modifier_1:
					// emit syntax tree node associated with production
					// struct-modifier: new

					s += "new";
				break;
				case production_kind.g_struct_modifier_2:
					// emit syntax tree node associated with production
					// struct-modifier: public

					s += "public";
				break;
				case production_kind.g_struct_modifier_3:
					// emit syntax tree node associated with production
					// struct-modifier: protected

					s += "protected";
				break;
				case production_kind.g_struct_modifier_4:
					// emit syntax tree node associated with production
					// struct-modifier: internal

					s += "internal";
				break;
				case production_kind.g_struct_modifier_5:
					// emit syntax tree node associated with production
					// struct-modifier: private

					s += "private";
				break;
				case production_kind.g_struct_modifier_6:
					// emit syntax tree node associated with production
					// struct-modifier: readonly

					s += "readonly";
				break;
				case production_kind.g_struct_modifier_7:
					// emit syntax tree node associated with production
					// struct-modifier: unsafe-modifier

					s += m_unsafe_modifier.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule struct-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule struct-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			struct_modifier.production_kind kind = (struct_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case struct_modifier.production_kind.g_struct_modifier_1:
					// traverse syntax tree node associated with production
					// struct-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case struct_modifier.production_kind.g_struct_modifier_2:
					// traverse syntax tree node associated with production
					// struct-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case struct_modifier.production_kind.g_struct_modifier_3:
					// traverse syntax tree node associated with production
					// struct-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case struct_modifier.production_kind.g_struct_modifier_4:
					// traverse syntax tree node associated with production
					// struct-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case struct_modifier.production_kind.g_struct_modifier_5:
					// traverse syntax tree node associated with production
					// struct-modifier: private

						m_private.Visit (visitor, appData);
				break;
				case struct_modifier.production_kind.g_struct_modifier_6:
					// traverse syntax tree node associated with production
					// struct-modifier: readonly

						m_readonly.Visit (visitor, appData);
				break;
				case struct_modifier.production_kind.g_struct_modifier_7:
					// traverse syntax tree node associated with production
					// struct-modifier: unsafe-modifier

						m_unsafe_modifier.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
			m_readonly?.reparent (this);
			m_unsafe_modifier?.reparent (this);
		}

		//
		// initialize object associated with syntax rule struct-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
			m_readonly = null;
			m_unsafe_modifier = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule struct-modifier

		// counter of all nodes associated with syntax rule struct-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule struct-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		[DataMember (Name = "m_readonly")] public SyntaxTreeToken m_readonly { get; private set; }
		[DataMember (Name = "m_unsafe_modifier")] public unsafe_modifier m_unsafe_modifier { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule struct-modifier

		// delegate function (callback) prototype associated with syntax rule struct-modifier
		public delegate bool struct_modifier_Callback (SyntaxTreeCallbackReason reason, struct_modifier.production_kind kind, struct_modifier p_struct_modifier);

		// event associated with syntax rule struct-modifier
		public event struct_modifier_Callback struct_modifier_Event;

		// event trigger associated with syntax rule struct-modifier
		public bool Raise_struct_modifier_Event (SyntaxTreeCallbackReason reason, struct_modifier.production_kind kind, struct_modifier p_struct_modifier)
		{
			bool? status = struct_modifier_Event?.Invoke (reason, kind, p_struct_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule struct-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule struct-modifier
		//

		public void Traverse (struct_modifier p_struct_modifier)
		{
			if (p_struct_modifier.isLocked())
				return;
			p_struct_modifier.dolock();
			struct_modifier.production_kind kind = (struct_modifier.production_kind) p_struct_modifier.kind;
			p_struct_modifier.turn_reset ();
			if (Raise_struct_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_struct_modifier))
			switch (kind)
			{
				case struct_modifier.production_kind.g_struct_modifier_1:
					// traverse syntax tree node associated with production
					// struct-modifier: new

				break;
				case struct_modifier.production_kind.g_struct_modifier_2:
					// traverse syntax tree node associated with production
					// struct-modifier: public

				break;
				case struct_modifier.production_kind.g_struct_modifier_3:
					// traverse syntax tree node associated with production
					// struct-modifier: protected

				break;
				case struct_modifier.production_kind.g_struct_modifier_4:
					// traverse syntax tree node associated with production
					// struct-modifier: internal

				break;
				case struct_modifier.production_kind.g_struct_modifier_5:
					// traverse syntax tree node associated with production
					// struct-modifier: private

				break;
				case struct_modifier.production_kind.g_struct_modifier_6:
					// traverse syntax tree node associated with production
					// struct-modifier: readonly

				break;
				case struct_modifier.production_kind.g_struct_modifier_7:
					// traverse syntax tree node associated with production
					// struct-modifier: unsafe-modifier

					if (Raise_struct_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_modifier))
						Traverse (p_struct_modifier.m_unsafe_modifier);
					p_struct_modifier.turn_inc ();
					Raise_struct_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_struct_modifier);
				break;
			}
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_struct_modifier);
			p_struct_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule struct-modifier
		//

		public void TraverseCommon (struct_modifier p_struct_modifier)
		{
			struct_modifier.production_kind kind = (struct_modifier.production_kind) p_struct_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_struct_modifier))
			switch (kind)
			{
				case struct_modifier.production_kind.g_struct_modifier_1:
					// traverse syntax tree node associated with production
					// struct-modifier: new

						TraverseCommon (p_struct_modifier.m_new);
				break;
				case struct_modifier.production_kind.g_struct_modifier_2:
					// traverse syntax tree node associated with production
					// struct-modifier: public

						TraverseCommon (p_struct_modifier.m_public);
				break;
				case struct_modifier.production_kind.g_struct_modifier_3:
					// traverse syntax tree node associated with production
					// struct-modifier: protected

						TraverseCommon (p_struct_modifier.m_protected);
				break;
				case struct_modifier.production_kind.g_struct_modifier_4:
					// traverse syntax tree node associated with production
					// struct-modifier: internal

						TraverseCommon (p_struct_modifier.m_internal);
				break;
				case struct_modifier.production_kind.g_struct_modifier_5:
					// traverse syntax tree node associated with production
					// struct-modifier: private

						TraverseCommon (p_struct_modifier.m_private);
				break;
				case struct_modifier.production_kind.g_struct_modifier_6:
					// traverse syntax tree node associated with production
					// struct-modifier: readonly

						TraverseCommon (p_struct_modifier.m_readonly);
				break;
				case struct_modifier.production_kind.g_struct_modifier_7:
					// traverse syntax tree node associated with production
					// struct-modifier: unsafe-modifier

						TraverseCommon (p_struct_modifier.m_unsafe_modifier);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_struct_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule struct-modifier

		//
		// create syntax tree node associated with production
		// struct-modifier: new

		//

		public struct_modifier struct_modifier_1 (SyntaxTreeToken p_token)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_token, 1);
			p_token.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_1, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifier: public

		//

		public struct_modifier struct_modifier_2 (SyntaxTreeToken p_token)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_token, 2);
			p_token.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_2, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifier: protected

		//

		public struct_modifier struct_modifier_3 (SyntaxTreeToken p_token)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_token, 3);
			p_token.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_3, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifier: internal

		//

		public struct_modifier struct_modifier_4 (SyntaxTreeToken p_token)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_token, 4);
			p_token.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_4, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifier: private

		//

		public struct_modifier struct_modifier_5 (SyntaxTreeToken p_token)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_token, 5);
			p_token.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_5, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifier: readonly

		//

		public struct_modifier struct_modifier_6 (SyntaxTreeToken p_token)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_token, 6);
			p_token.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_6, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// struct-modifier: unsafe-modifier

		//

		public struct_modifier struct_modifier_7 (unsafe_modifier p_unsafe_modifier)
		{
			struct_modifier p_struct_modifier_ref = new struct_modifier(p_unsafe_modifier);
			p_unsafe_modifier.parent = p_struct_modifier_ref;
			Raise_struct_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, struct_modifier.production_kind.g_struct_modifier_7, p_struct_modifier_ref);
			return p_struct_modifier_ref;
		}
		#endregion
	};
}
